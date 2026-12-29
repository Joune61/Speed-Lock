"""Ekran simgesini, sesleri, birimi ve VISE menüsü kuralını oyunsuz dener; istenirse simgeyi resme çizer.
Gereken: pip install lupa pillow      Kullanım: python gorunum.py [resim.png]"""
import pathlib, sys
from lupa import luajit21 as lua

BETIK = pathlib.Path(__file__).resolve().parent.parent / "scripts" / "Speed_Lock.luau"

class Oyun:
    def __init__(self, ayarlar=None, boy=1080, px_var=True):
        self.ayar, self.hiz, self.tus, self.ms = dict(ayarlar or {}), 80 / 3.6, False, 5000
        self.sesler, self.cizim, self.sinir, self.gunluk, self.isinma = [], [], None, [], 0
        def call(ad, _imza, *a):
            ad = ad.split("::")[1]
            if ad == "SET_ENTITY_MAX_SPEED": self.sinir = a[1]; return None
            return {"PLAYER_PED_ID": "ben", "IS_PED_IN_ANY_VEHICLE": True, "GET_VEHICLE_PED_IS_USING": "arac", "GET_PED_IN_VEHICLE_SEAT": "ben",
                    "GET_ENTITY_MODEL": "m", "IS_THIS_MODEL_A_CAR": True, "GET_ENTITY_SPEED": self.hiz, "GET_PLAYER_WANTED_LEVEL": 0,
                    "_GET_PAUSE_STATE_FLAGS": 0}.get(ad, False)
        def yaz(k, v): self.ayar[k] = v
        def ses(yol, _x, _y, _z, secenek):
            assert (BETIK.parent / yol).stat().st_size > 1000, yol
            if secenek["volume"] == 0: self.isinma += 1; return 1
            self.sesler.append(yol.split("/")[-1]); return 1
        def ciz(tur, sonuc=None):
            def f(*a): self.cizim.append((tur, *a)); return sonuc
            return f
        L = lua.LuaRuntime(unpack_returned_tuples=True); g = L.globals()
        g.PY = L.table_from({"call": call, "yaz": yaz, "oku": self.ayar.get, "ses": ses, "log": self.gunluk.append, "tus": lambda _: self.tus, "ms": lambda: self.ms,
            "rect": ciz("dolu"), "cerceve": ciz("cerceve"), "px": ciz("yazi", px_var), "yazi": ciz("duz"), "ekran": lambda: (boy * 16 / 9, boy)})
        L.execute("""vise = { log = PY.log, native = { call = PY.call, available = function() return true end, handle_valid = function(h) return h ~= nil end },
            storage = { get = PY.oku, set = PY.yaz }, input = { just_pressed = PY.tus, pad_just_pressed = function() return false end }, audio = { play_at = PY.ses },
            perf = { now_ms = PY.ms }, story = { is_mission_active = function() return false end }, gameui = { phone = { is_open = function() return false end } },
            ui = { on_menu = function(f) MENU = f end, on_hud = function(f) HUD = f end, viewport_size = PY.ekran, draw_rect = PY.rect, draw_rect_outline = PY.cerceve, draw_text_px = PY.px, draw_text = PY.yazi },
            on_tick = function(f) TICK = f end, on_unload = function() end }""")
        L.execute(BETIK.read_text(encoding="utf-8")); self.g = g
    def bas(self): self.tus = True; self.g.TICK(0.016); self.tus = False; self.ms += 16
    def kare(self): self.cizim.clear(); self.g.HUD(); return list(self.cizim)

o = Oyun(); assert o.kare() == [], "kilit yokken simge çizilmemeli"
o.bas(); k = o.kare(); assert [c[3] for c in k if c[0] == "yazi"] == ["80"], k
assert o.sesler == ["kilitle.wav"]
assert o.isinma == 1, "ses motoru bir kez ısınmalı"
o.bas(); assert o.kare() == [] and o.sesler == ["kilitle.wav", "ac.wav"] and o.sinir == -1
o = Oyun({"unit": "mph"}); o.bas(); assert [c[3] for c in o.kare() if c[0] == "yazi"] == ["50"]
o = Oyun({"show_icon": "off", "sound": False}); o.bas(); assert o.kare() == [] and o.sesler == [] and o.sinir > 0
o = Oyun(px_var=False); o.bas(); assert [c[3] for c in o.kare() if c[0] == "duz"] == ["80"], "eski arayüzde sayı kaybolmamalı"
o = Oyun(); o.g.MENU(); o.bas(); assert o.sinir is None, "VISE menüsü açıkken kilitlenmemeli"
o.ms += 400; o.bas(); assert o.sinir > 0
assert not [g for g in o.gunluk if "başarısız" in g], o.gunluk
print("simge, ses, birim ve menü denemeleri geçti")

if len(sys.argv) > 1:
    from PIL import Image, ImageDraw, ImageFont
    r = Image.new("RGB", (900, 260), (92, 110, 120)); b = 3
    for i, (hiz, ayar) in enumerate([(80, {}), (214, {})]):
        o = Oyun(ayar); o.hiz = hiz / 3.6; o.bas(); d = ImageDraw.Draw(r, "RGBA")
        for c in o.kare():
            x, y = (c[1] - 372) * b + 40 + i * 420, (c[2] - 1002) * b + 60
            if c[0] == "yazi": d.text((x, y), c[3], fill="white", font=ImageFont.truetype("seguisb.ttf", int(c[4] * b)))
            else:
                renk = tuple(int(v * 255) for v in c[5:9]); kutu = (x, y, x + c[3] * b, y + c[4] * b)
                if c[0] == "dolu": d.rounded_rectangle(kutu, c[9] * b, fill=renk)
                else: d.rounded_rectangle(kutu, c[9] * b, outline=renk, width=int(c[10] * b))
    r.save(sys.argv[1])
