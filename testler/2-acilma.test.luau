local T = require("vise_test")
local SINIR = "ENTITY::SET_ENTITY_MAX_SPEED"

local function sonSinir()
    local c = T.calls(SINIR, "h,f32")
    return #c > 0 and c[#c][2] or nil, #c > 0 and c[#c][1] or nil
end
local function kilitli() local h = sonSinir(); return h ~= nil and h > 0 end
local function basVeBekle() T.press("Y"); T.wait(50) end
local function hazirla()
    T.reset()
    T.fake("PLAYER::PLAYER_PED_ID", "h", 1)
    T.fake("PED::IS_PED_IN_ANY_VEHICLE", "b", true)
    T.fake("PED::GET_VEHICLE_PED_IS_USING", "h", 50)
    T.fake("VEHICLE::GET_PED_IN_VEHICLE_SEAT", "h", 1)
    T.fake("ENTITY::GET_ENTITY_MODEL", "u64", 1001)
    T.fake("VEHICLE::IS_THIS_MODEL_A_CAR", "b", true)
    T.fake("ENTITY::GET_ENTITY_SPEED", "f32", 80 / 3.6)
    T.wait(50)
end
local function kilitleyipBasla() hazirla(); basVeBekle(); T.truthy(kilitli(), "başta kilitlenmeliydi") end

-- Her olay kilidi açmalı, eski araçta sınır bırakmamalı ve olay bitince kilit geri gelmemeli.
local OLAYLAR = {
    { "araçtan inince", "PED::IS_PED_IN_ANY_VEHICLE", "b", false, true },
    { "başka araca geçince", "PED::GET_VEHICLE_PED_IS_USING", "h", 51, 50 },
    { "ölünce", "ENTITY::IS_ENTITY_DEAD", "b", true, false },
    { "yakalanınca", "PLAYER::IS_PLAYER_BEING_ARRESTED", "b", true, false },
    { "karakter değişince", "PLAYER::PLAYER_PED_ID", "h", 2, 1 },
    { "karakter yokken", "PLAYER::PLAYER_PED_ID", "h", 0, 1 },
    { "polis takibi başlayınca", "PLAYER::GET_PLAYER_WANTED_LEVEL", "i32", 1, 0 },
    { "görev başlayınca", "VISE::_IS_MISSION_ACTIVE", "b", true, false },
}
for _, o in ipairs(OLAYLAR) do
    T.test(o[1] .. " kilit açılır ve geri gelmez", function()
        kilitleyipBasla()
        T.fake(o[2], o[3], o[4]); T.wait(100)
        local hiz, arac = sonSinir()
        T.equal(hiz, -1); T.equal(arac, 50)
        T.fake(o[2], o[3], o[5]); T.wait(1200)
        T.equal((sonSinir()), -1)
    end)
end

T.test("görevdeyken tuş bir şey yapmaz, görev bitince çalışır", function()
    hazirla()
    T.fake("VISE::_IS_MISSION_ACTIVE", "b", true)
    basVeBekle(); T.assert_not_called(SINIR)
    T.fake("VISE::_IS_MISSION_ACTIVE", "b", false)
    basVeBekle(); T.truthy(kilitli())
    basVeBekle()
end)

T.test("takip sürerken yeniden kilitlenebilir, seviye artınca açılmaz", function()
    kilitleyipBasla()
    T.fake("PLAYER::GET_PLAYER_WANTED_LEVEL", "i32", 1); T.wait(50)
    T.equal((sonSinir()), -1)
    basVeBekle(); T.truthy(kilitli())
    T.fake("PLAYER::GET_PLAYER_WANTED_LEVEL", "i32", 3); T.wait(1200)
    T.truthy(kilitli())
    -- Takip bitip yenisi başlarsa bu yeni bir takiptir.
    T.fake("PLAYER::GET_PLAYER_WANTED_LEVEL", "i32", 0); T.wait(100); T.truthy(kilitli())
    T.fake("PLAYER::GET_PLAYER_WANTED_LEVEL", "i32", 1); T.wait(100); T.equal((sonSinir()), -1)
end)

T.test("menü ya da telefon açıkken tuş kilidi değiştirmez", function()
    for _, e in ipairs({ { "MISC::_GET_PAUSE_STATE_FLAGS", "i32", 1, 0 }, { "MOBILE::_IS_PED_MOBILE_PHONE_ACTIVE", "b", true, false } }) do
        hazirla()
        T.fake(e[1], e[2], e[3]); basVeBekle(); T.assert_not_called(SINIR)
        T.fake(e[1], e[2], e[4]); basVeBekle(); T.truthy(kilitli())
        T.fake(e[1], e[2], e[3]); basVeBekle(); T.truthy(kilitli())
        T.fake(e[1], e[2], e[4]); basVeBekle(); T.equal((sonSinir()), -1)
    end
end)

T.test("mod yeniden yüklenince sınır kalkar", function()
    kilitleyipBasla()
    T.reload("Speed_Lock"); T.wait(1200)
    T.equal((sonSinir()), -1)
end)
