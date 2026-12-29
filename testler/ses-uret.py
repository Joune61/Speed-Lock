"""Kilit seslerini üretir: scripts/Speed_Lock/kilitle.wav ve ac.wav. Hazır kayıt kullanılmaz."""
import math, pathlib, random, struct, wave

HIZ = 44100
KLASOR = pathlib.Path(__file__).resolve().parent.parent / "scripts" / "Speed_Lock"

def tik(ad, frekans):
    r, ornekler = random.Random(1), []
    for i in range(int(HIZ * 0.07)):
        t = i / HIZ
        v = math.sin(2 * math.pi * frekans * t) * math.exp(-t * 90) + 0.45 * math.sin(2 * math.pi * frekans * 2.7 * t) * math.exp(-t * 160)
        v += r.uniform(-1, 1) * 0.5 * math.exp(-t * 700)  # tıkın ilk vuruşu
        ornekler.append(int(max(-1, min(1, v * 0.6 * min(1, i / 20))) * 32767))
    with wave.open(str(KLASOR / ad), "wb") as w:
        w.setnchannels(1); w.setsampwidth(2); w.setframerate(HIZ)
        w.writeframes(struct.pack(f"<{len(ornekler)}h", *ornekler))

tik("kilitle.wav", 1500)
tik("ac.wav", 950)
