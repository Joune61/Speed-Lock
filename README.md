# Speed Lock

A VISE script for GTA VI story mode. Press one key while driving and your current speed becomes the top speed. Press it again and the limit is gone.

[![Speed Lock in the game](resimler/tanitim.webp)](resimler/tanitim.mp4)

**[Watch the video with sound](resimler/tanitim.mp4)** (35 seconds)

[Türkçe aşağıda](#türkçe)

## What it does

- Press `Y` while driving: the car cannot go faster than it was going at that moment.
- You keep the throttle, brakes and steering. The mod never accelerates for you, so it is not a cruise control.
- Nitro does not break the limit.
- While locked, a small lock icon shows the speed. You hear a short click when you lock and unlock.
- Works in cars, trucks and motorcycles, from 20 km/h up. Does nothing in boats, planes, helicopters and on bicycles.

The lock opens by itself when you leave or change the vehicle, die, get arrested, switch character, or when the police start chasing you. You can lock again during the chase.

It is meant to stay off during missions and races. This part has not been tested in the game yet.

## Install

**You need:** GTA VI 1.0.2.1 on a PC port, and [VISE](https://github.com/letilav0/VISE). Played on VODKA with VISE 1.2.0.

1. Download `Speed_Lock-1.0.0.zip` from [Releases](../../releases/latest) and extract it.
2. Close the game and open `Speed_Lock-Setup.exe`. It finds your port by itself. If it does not, click **Choose** and pick the port's `.exe` file.
3. If VISE is missing or outdated, the installer asks and gets the latest version from its official GitHub page, after checking the publisher's signature and SHA-256.
4. Click **INSTALL**.

The installer needs no administrator rights. It is not signed, so Windows may show a warning. It speaks eight languages; the translations have not been checked by native speakers yet.

### By hand

Copy the `scripts` folder from the zip into your VISE installation, next to the port's `.exe`:

```
scripts/Speed_Lock.luau
scripts/Speed_Lock/   (2 sounds)
```

## PengVIn

In PengVIn, `Y` already opens the car's roof. Use `L` instead:

1. Start the game once with the mod, then close it.
2. Open `scripts/.data/Speed_Lock.json`.
3. Change `"key":"auto"` to `"key":"L"`, save, and start the game.

The mod has not been tried on PengVIn yet.

## Settings

The mod creates `scripts/.data/Speed_Lock.json` the first time it runs. Close the game, change a value and start the game again.

| Setting | Default | Values |
|---|---|---|
| `key` | `"auto"` | `"auto"` is `Y`. Any other key name works too, such as `"L"` or `"F6"` |
| `controller` | `"none"` | A controller button, such as `"DPAD_UP"` |
| `unit` | `"kmh"` | `"kmh"` or `"mph"`, for the number on the screen |
| `min_speed` | `20` | Lowest speed you can lock, always in km/h |
| `sound` | `"on"` | `"on"` or `"off"` |
| `show_icon` | `"on"` | `"on"` or `"off"` |
| `unlock_on_wanted` | `"on"` | `"off"` keeps the lock when the police chase you |

## Remove

Click **Remove** in the installer, or delete `Speed_Lock.luau`, the `Speed_Lock` folder and `.data/Speed_Lock.json` from `scripts`. The mod changes no game file and no save.

## If it does not work

Look for lines that start with `[Speed_Lock]` in `vise.log`, next to the port's `.exe`. If a key press was ignored, the reason is written there (in Turkish).

## Build

The installer is built with the C# compiler that comes with Windows:

```powershell
powershell -ExecutionPolicy Bypass -File paketle.ps1                    # cikti\Speed_Lock-1.0.0.zip
powershell -ExecutionPolicy Bypass -File kurulum\derle.ps1 -Deneme      # installer tests
```

The installer's heading font is [Barlow](https://github.com/jpt/barlow) (SIL Open Font License, `kurulum/yazi/OFL.txt`).

Fan-made. Not affiliated with Rockstar Games.

---

## Türkçe

GTA VI hikâye modu için VISE betiği. Araç sürerken tek tuşa basarsın, o anki hızın üst sınır olur. Tekrar basınca sınır kalkar.

**[Tanıtım videosunu sesli izle](resimler/tanitim.mp4)** (35 saniye)

- Araç sürerken `Y`'ye bas: araç o andaki hızını geçemez.
- Gaz, fren ve direksiyon sende kalır. Mod gaza kendisi basmaz, yani hız sabitleyici değildir.
- Nitro da sınırı geçirmez.
- Kilitliyken küçük bir kilit simgesi ve hız görünür. Kilitlenince ve açılınca kısa bir "tık" sesi çalar.
- Araba, kamyon ve motosiklette, 20 km/s ve üstünde çalışır. Tekne, uçak, helikopter ve bisiklette bir şey yapmaz.

Araçtan inince, araç değiştirince, ölünce, yakalanınca, karakter değişince ve polis peşine düşünce kilit kendiliğinden açılır. Takip sürerken yeniden kilitleyebilirsin.

Görevlerde ve yarışlarda çalışmaması gerekir. Bu kısım oyunda henüz denenmedi.

### Kurulum

**Gereken:** PC portunda GTA VI 1.0.2.1 ve [VISE](https://github.com/letilav0/VISE). VODKA'da, VISE 1.2.0 ile oynanarak denendi.

1. [Releases](../../releases/latest) bölümünden `Speed_Lock-1.0.0.zip` dosyasını indir ve bir klasöre çıkar.
2. Oyunu kapat ve `Speed_Lock-Setup.exe` dosyasını aç. Portunu kendisi bulur; bulamazsa **Seç** ile portun `.exe` dosyasını göster.
3. VISE yoksa ya da eskiyse program sorar. Onaylarsan son sürümünü resmî GitHub sayfasından indirir, yapımcının imzasını ve SHA-256 özetini denetleyip kurar.
4. **KUR** düğmesine bas.

Program yönetici izni istemez. İmzalı olmadığı için Windows uyarı gösterebilir.

**Elle:** Zip içindeki `scripts` klasörünü, VISE'ın kurulu olduğu klasöre (portun `.exe` dosyasının yanına) kopyala:

```
scripts/Speed_Lock.luau
scripts/Speed_Lock/   (2 ses dosyası)
```

### PengVIn kullanıyorsan

PengVIn'de `Y` zaten aracın tavanını açar. Onun yerine `L` kullan:

1. Oyunu modla bir kez aç, sonra kapat.
2. `scripts/.data/Speed_Lock.json` dosyasını aç.
3. `"key":"auto"` yazan yeri `"key":"L"` yap, kaydet ve oyunu aç.

Mod PengVIn'de henüz denenmedi.

### Ayarlar

Mod ilk açılışta `scripts/.data/Speed_Lock.json` dosyasını oluşturur. Oyunu kapat, değeri değiştir ve oyunu yeniden aç.

| Ayar | Varsayılan | Değerler |
|---|---|---|
| `key` | `"auto"` | `"auto"` `Y` demektir. `"L"` ya da `"F6"` gibi başka bir tuş da yazılabilir |
| `controller` | `"none"` | `"DPAD_UP"` gibi bir kontrolcü tuşu |
| `unit` | `"kmh"` | Ekrandaki sayı için `"kmh"` ya da `"mph"` |
| `min_speed` | `20` | Kilitlenebilecek en düşük hız, her zaman km/s |
| `sound` | `"on"` | `"on"` ya da `"off"` |
| `show_icon` | `"on"` | `"on"` ya da `"off"` |
| `unlock_on_wanted` | `"on"` | `"off"` yaparsan polis peşine düşünce kilit açılmaz |

### Kaldırma

Kurulum programında **Kaldır** düğmesine bas ya da `scripts` içinden `Speed_Lock.luau` dosyasını, `Speed_Lock` klasörünü ve `.data/Speed_Lock.json` dosyasını sil. Mod oyun dosyalarını ve kayıtları değiştirmez.

### Çalışmazsa

Portun `.exe` dosyasının yanındaki `vise.log` dosyasında `[Speed_Lock]` ile başlayan satırlara bak. Tuş yok sayıldıysa nedeni orada yazar.

Hayran yapımıdır. Rockstar Games ile bağlantısı yoktur.
