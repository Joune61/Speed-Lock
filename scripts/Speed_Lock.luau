-- Speed Lock 1.0.0 - GTA VI 1.0.2.1 için hız kilidi (VISE betiği)
--
-- Araç sürerken Y: o anki hız üst sınır olur. Tekrar Y: sınır kalkar.
-- Mod gaza basmaz; gaz, fren ve direksiyon oyuncuda kalır.
--
-- Ayarlar: scripts/.data/Speed_Lock.json (ilk açılışta oluşur, değişiklik oyun yeniden açılınca geçerli olur)
-- Kaldırmak için bu dosyayı, yanındaki Speed_Lock klasörünü ve ayar dosyasını sil.

-- ───────────────────────── Yardımcılar ─────────────────────────

local function kaydet(metin)
    vise.log("[Speed_Lock] " .. string.sub(metin, 1, 220))
end

-- Bir işlevi güvenle çağırır. Aynı hata günlüğe yalnızca bir kez yazılır.
local bozuk = {}
local function guvenle(ad, islev, ...)
    local sonuc = { pcall(islev, ...) }
    if sonuc[1] then return sonuc[2], sonuc[3] end
    if not bozuk[ad] then
        bozuk[ad] = true
        kaydet("çağrı başarısız: " .. ad .. " - " .. tostring(sonuc[2]))
    end
    return nil
end
local function oyun(islev, imza, ...) return guvenle(islev, vise.native.call, islev, imza, ...) end

-- ───────────────────────── Ayarlar ─────────────────────────

local TUSLAR, KOL_TUSLARI = {}, {}
for ad in string.gmatch("A B C D E F G H I J K L M N O P Q R S T U V W X Y Z 0 1 2 3 4 5 6 7 8 9 "
    .. "F1 F2 F3 F4 F5 F6 F7 F8 F9 F10 F11 F12 SPACE LSHIFT RSHIFT LCTRL RCTRL LALT RALT ENTER TAB BACKSPACE CAPSLOCK "
    .. "UP DOWN LEFT RIGHT HOME END PAGEUP PAGEDOWN INSERT DELETE MOUSE3 MOUSE4 MOUSE5 "
    .. "NUMPAD0 NUMPAD1 NUMPAD2 NUMPAD3 NUMPAD4 NUMPAD5 NUMPAD6 NUMPAD7 NUMPAD8 NUMPAD9 MULTIPLY ADD SUBTRACT DECIMAL DIVIDE "
    .. "SEMICOLON EQUALS COMMA MINUS PERIOD SLASH GRAVE LBRACKET BACKSLASH RBRACKET APOSTROPHE", "%S+") do TUSLAR[ad] = true end
for ad in string.gmatch("A B X Y CROSS CIRCLE SQUARE TRIANGLE LB RB L1 R1 LT RT L2 R2 LS RS L3 R3 "
    .. "START OPTIONS BACK VIEW SELECT SHARE CREATE TOUCHPAD DPAD_UP DPAD_DOWN DPAD_LEFT DPAD_RIGHT", "%S+") do KOL_TUSLARI[ad] = true end

local function buyuk(v) return string.upper(tostring(v)) end
local function acikMi(v)
    if v == true or buyuk(v) == "ON" then return true end
    if v == false or buyuk(v) == "OFF" then return false end
    return nil
end

-- Ayarı okur. Dosyada yoksa varsayılanı yazar, tanınmıyorsa varsayılanı kullanır.
local function ayar(ad, varsayilan, cevir)
    local deger = guvenle("ayar okuma", vise.storage.get, ad)
    if deger == nil then
        guvenle("ayar yazma", vise.storage.set, ad, varsayilan)
        return cevir(varsayilan)
    end
    local sonuc = cevir(deger)
    if sonuc ~= nil then return sonuc end
    kaydet("ayar tanınmadı: " .. ad .. " = " .. tostring(deger) .. "; " .. tostring(varsayilan) .. " kullanılıyor")
    return cevir(varsayilan)
end

local AYAR = {
    tus = ayar("key", "auto", function(v)
        if buyuk(v) == "AUTO" then return "Y" end
        return TUSLAR[buyuk(v)] and buyuk(v) or nil
    end),
    kol = ayar("controller", "none", function(v)
        if buyuk(v) == "NONE" then return false end
        return KOL_TUSLARI[buyuk(v)] and buyuk(v) or nil
    end),
    carpan = ayar("unit", "kmh", function(v) return ({ KMH = 3.6, MPH = 2.236936 })[buyuk(v)] end),
    enAz = ayar("min_speed", 20, function(v) -- her zaman km/s
        v = tonumber(v)
        return v and v >= 1 and v <= 400 and v or nil
    end),
    ses = ayar("sound", "on", acikMi),
    simge = ayar("show_icon", "on", acikMi),
    poliste = ayar("unlock_on_wanted", "on", acikMi),
}

-- ───────────────────────── Araç ─────────────────────────

-- Yalnızca araba, kamyon ve motosiklet. Oyunda kamyon da "araba", bisiklet ise ayrı bir türdür.
local modeller = {}
local function uygunMu(arac)
    local model = oyun("ENTITY::GET_ENTITY_MODEL", "h->u64", arac)
    if not model then return false end
    if modeller[model] == nil then
        modeller[model] = oyun("VEHICLE::IS_THIS_MODEL_A_CAR", "u64->b", model) == true
            or oyun("VEHICLE::IS_THIS_MODEL_A_BIKE", "u64->b", model) == true
    end
    return modeller[model]
end

-- Oyuncunun sürdüğü araç; araçta değilse ya da yolcuysa nil.
local function surulenArac(ben)
    if oyun("PED::IS_PED_IN_ANY_VEHICLE", "h,b,b,b->b", ben, false, false, false) ~= true then return nil end
    local arac = oyun("PED::GET_VEHICLE_PED_IS_USING", "h,b->h", ben, false)
    if not arac or not vise.native.handle_valid(arac) then return nil end
    return oyun("VEHICLE::GET_PED_IN_VEHICLE_SEAT", "h,i32->h", arac, -1) == ben and arac or nil
end

-- Sınır aracın fizik gövdesine yazılır; nitro ve yokuş da geçemez.
-- SET_VEHICLE_MAX_SPEED kullanılmaz: oyun orada değeri 25 m/s'ye (90 km/s) kırpar ve geri almanın yolu yoktur.
-- Burada tam -1 değeri, aracın kendi varsayılanını geri koyar (1.0.2.1, RVA 0x02751180).
local VARSAYILAN_HIZ = -1
local function sinirKoy(arac, hiz) oyun("ENTITY::SET_ENTITY_MAX_SPEED", "h,f32->", arac, hiz) end

-- ───────────────────────── Oyunun durumu ─────────────────────────

-- Oyunun görev işareti. Yan görevleri ve yarışları da kapsadığı oyunda doğrulanmalı.
local gorevSorunu = false
local function gorevdeMi()
    local evet, neden = guvenle("vise.story.is_mission_active", vise.story.is_mission_active)
    if evet == nil and not gorevSorunu then
        gorevSorunu = true
        kaydet("görev durumu okunamıyor: " .. tostring(neden))
    end
    return evet == true
end

local viseMenusu = -1000 -- VISE menüsünün son çizildiği an (ms)
vise.ui.on_menu(function() viseMenusu = vise.perf.now_ms() end)

-- Tuşun başka bir işe yaradığı ekran; yoksa nil.
local function acikEkran(ben)
    local duraklatma = oyun("MISC::_GET_PAUSE_STATE_FLAGS", "->i32")
    if type(duraklatma) == "number" and duraklatma ~= 0 then return "menü açık (" .. duraklatma .. ")" end
    if vise.perf.now_ms() - viseMenusu < 250 then return "VISE menüsü açık" end
    if oyun("MOBILE::_IS_PED_MOBILE_PHONE_ACTIVE", "h->b", ben) == true
        or guvenle("vise.gameui.phone.is_open", vise.gameui.phone.is_open) == true then return "telefon açık" end
    return nil
end

local aranma = nil -- son görülen aranma seviyesi
-- Takip yeni başladıysa true. Süren takipte seviye artsa da false: oyuncu isterse yeniden kilitleyebilir.
local function takipBasladi(ben)
    local seviye = oyun("PLAYER::GET_PLAYER_WANTED_LEVEL", "h->i32", ben)
    if type(seviye) ~= "number" then return false end
    local basladi = aranma == 0 and seviye > 0
    aranma = seviye
    return basladi
end

-- ───────────────────────── Ses ve simge ─────────────────────────

local function tik(ad, duzey)
    if not AYAR.ses then return end
    -- Dinleyici konumu verilmediği için ses ortadan ve sabit düzeyde duyulur.
    guvenle("vise.audio.play_at", vise.audio.play_at, "Speed_Lock/" .. ad .. ".wav", 0, 0, 0, { volume = duzey or 0.6, near = 50000, far = 100000 })
end

-- Simgenin yeri: minimap'in sağı. 1080 satırlık ekrana göre piksel; başka çözünürlükte ölçeklenir.
local SIMGE = { soldan = 372, alttan = 78 }
local gosterge = nil -- ekrandaki sayı; kilit kapalıyken nil

vise.ui.on_hud(function()
    if not gosterge then return end
    local ui = vise.ui
    local _, boy = ui.viewport_size()
    if boy <= 0 then return end
    local o = boy / 1080
    local x, y = SIMGE.soldan * o, boy - SIMGE.alttan * o
    ui.draw_rect(x, y, (52 + 14 * #gosterge) * o, 40 * o, 0.04, 0.05, 0.08, 0.72, 8 * o)
    ui.draw_rect_outline(x + 15 * o, y + 8 * o, 12 * o, 18 * o, 1, 1, 1, 1, 6 * o, 2.5 * o)
    ui.draw_rect(x + 11 * o, y + 18 * o, 20 * o, 14 * o, 1, 1, 1, 1, 3 * o)
    if not ui.draw_text_px(x + 40 * o, y + 7 * o, gosterge, 24 * o, 1, 1, 1, 1, 1, 0) then
        ui.draw_text(x + 40 * o, y + 11 * o, gosterge, 1, 1, 1, 1)
    end
end)

-- ───────────────────────── Kilit ─────────────────────────

local YENILE = 0.5 -- saniye; oyun aracın fiziğini yeniden kurarsa sınır kaybolmasın
local kilit = nil -- { arac, ben, hiz (m/s), sayac, enYuksek }
local izleme = nil -- açıldıktan sonra 15 sn ulaşılan hız; sınırın kalktığı günlükten görülsün diye

local function izlemeyiBitir()
    if izleme then kaydet(string.format("açıldıktan sonra en yüksek %.1f km/s (sınır %.1f idi)", izleme.enYuksek * 3.6, izleme.hiz * 3.6)) end
    izleme = nil
end

local function ac(sebep)
    sinirKoy(kilit.arac, VARSAYILAN_HIZ)
    kaydet(string.format("açıldı: %s; kilitliyken en yüksek %.1f km/s", sebep, kilit.enYuksek * 3.6))
    izleme = { arac = kilit.arac, hiz = kilit.hiz, enYuksek = 0, kalan = 15 }
    kilit, gosterge = nil, nil
    tik("ac")
end

local function kilitle(ben, arac)
    if not arac then return kaydet("tuş yok sayıldı: araç sürülmüyor") end
    if not uygunMu(arac) then return kaydet("tuş yok sayıldı: bu araç türünde çalışmaz") end
    if gorevdeMi() then return kaydet("tuş yok sayıldı: görev ya da yarış") end
    local hiz = oyun("ENTITY::GET_ENTITY_SPEED", "h->f32", arac)
    if type(hiz) ~= "number" or not (hiz * 3.6 >= AYAR.enAz) then return kaydet("tuş yok sayıldı: hız yetersiz") end
    izlemeyiBitir()
    kilit = { arac = arac, ben = ben, hiz = hiz, sayac = 0, enYuksek = hiz }
    sinirKoy(arac, hiz)
    if AYAR.simge then gosterge = string.format("%.0f", hiz * AYAR.carpan) end
    tik("kilitle")
    kaydet(string.format("kilitlendi: %.1f km/s", hiz * 3.6))
end

local isindi = false
vise.on_tick(function(dt)
    -- VISE ses motorunu ilk seste açar (~26 ms). Sessiz bir ses, takılmayı kilitleme anından yüklenmeye alır.
    if not isindi then
        isindi = true
        tik("kilitle", 0)
    end
    local basildi = vise.input.just_pressed(AYAR.tus) or (AYAR.kol and vise.input.pad_just_pressed(AYAR.kol))
    if not vise.native.available() then return end
    local ben = oyun("PLAYER::PLAYER_PED_ID", "->h")
    if not ben or not vise.native.handle_valid(ben) then
        if kilit then ac("karakter yok") end
        return
    end
    local arac, takip = surulenArac(ben), takipBasladi(ben)

    local o = kilit or izleme
    if o and arac == o.arac then
        local hiz = oyun("ENTITY::GET_ENTITY_SPEED", "h->f32", arac)
        if type(hiz) == "number" and hiz > o.enYuksek then o.enYuksek = hiz end
    end
    if izleme then
        izleme.kalan = izleme.kalan - dt
        if izleme.kalan <= 0 or arac ~= izleme.arac then izlemeyiBitir() end
    end

    if kilit then
        local sebep = (kilit.ben ~= ben and "karakter değişti")
            or (oyun("ENTITY::IS_ENTITY_DEAD", "h->b", ben) == true and "oyuncu öldü")
            or (oyun("PLAYER::IS_PLAYER_BEING_ARRESTED", "h,b->b", ben, true) == true and "oyuncu yakalandı")
            or (kilit.arac ~= arac and "araçtan inildi ya da araç değişti")
            or (takip and AYAR.poliste and "polis takibi")
            or (gorevdeMi() and "görev ya da yarış")
        if sebep then return ac(sebep) end
        kilit.sayac = kilit.sayac + dt
        if kilit.sayac >= YENILE then
            kilit.sayac = 0
            sinirKoy(kilit.arac, kilit.hiz)
        end
    end
    if not basildi then return end
    local ekran = acikEkran(ben)
    if ekran then return kaydet("tuş yok sayıldı: " .. ekran) end
    if kilit then ac("tuş") else kilitle(ben, arac) end
end)

vise.on_unload(function()
    if kilit then ac("mod kapandı") end
end)

kaydet("yüklendi; tuş " .. AYAR.tus)
