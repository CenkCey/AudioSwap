<p align="center">
  <img src="docs/icon.png" width="96" alt="AudioSwap logo">
</p>

<h1 align="center">AudioSwap</h1>

<p align="center">
  Windows'ta seçtiğin iki ses çıkışı arasında tek tıkla veya tek kısayolla geçiş yap.<br>
  <sub>Switch the Windows default audio output between two devices with one click or one hotkey.</sub>
</p>

---

## Neden?

Kulaklık ile hoparlör (ya da monitör hoparlörü) arasında sık geçiş yapıyorsan, her seferinde
*Ayarlar → Ses → Çıkış* menüsüne girmek yorucu. AudioSwap sistem tepsisinde küçük bir simge olarak
durur; iki cihazı bir kez seçersin, sonrası tek tık.

## Özellikler

- **Tek tıkla geçiş:** Görev çubuğundaki (sistem tepsisi) simgeye sol tıkla, A ↔ B.
- **Global kısayol:** Varsayılan `Ctrl + Alt + F1`; ayarlardan istediğin kombinasyonu ata.
- **Tüm rolleri değiştirir:** Varsayılan cihaz, iletişim cihazı ve multimedya cihazı birlikte değişir.
- **Windows ile başlat:** Varsayılan açık, ayarlardan kapatılabilir.
- **Windows 11 görünümü:** Fluent tema, sistem vurgu rengi, açık/koyu temaya otomatik uyum.
- **Hafif:** ~250 KB tek dosya, ek kütüphane yok, internet bağlantısı yok, veri toplamaz.

## Ekran görüntüleri

| Ayarlar | Kısayol yakalama |
|---|---|
| ![Ayarlar penceresi](docs/settings.png) | ![Kısayol yakalama](docs/hotkey-capture.png) |

Üstteki kart şu an çalan cihazı ve A/B rozetini gösterir. Kısayol kutusuna tıklayınca
*"Tuşlara bas…"* durumuna geçer; yeni kombinasyona basman yeterli.

## Kurulum

1. [.NET 10 Desktop Runtime](https://dotnet.microsoft.com/download/dotnet/10.0) kurulu değilse kur (x64).
2. [Releases](https://github.com/CenkCey/AudioSwap/releases/latest) sayfasından `AudioSwap.exe`'yi indir.
3. Exe'yi kalıcı bir klasöre koy (ör. `%LocalAppData%\Programs\AudioSwap`) ve çalıştır.
4. İlk açılışta ayarlar penceresi gelir: Çıkış A ve Çıkış B'yi seç, **Kaydet**.

> Windows SmartScreen imzasız exe için uyarı gösterebilir: *Ek bilgi → Yine de çalıştır*.

## Kullanım

| Eylem | Sonuç |
|---|---|
| Tepsi simgesine **sol tık** | A ↔ B geçişi |
| `Ctrl + Alt + F1` (veya seçtiğin kısayol) | A ↔ B geçişi |
| Tepsi simgesine **sağ tık** | Geçiş yap · Ayarlar · Çıkış |
| Simgenin üzerine gelmek | Aktif cihaz adı |

Aktif cihaz A ise B'ye, değilse A'ya geçilir.

> Windows yeni tepsi simgelerini `^` menüsünde gizleyebilir. Simgeyi görev çubuğuna sürükleyerek
> her zaman görünür yap.

## Kaldırma

1. Ayarlardan **Windows ile başlat**'ı kapat ve kaydet (başlangıç kaydını siler).
2. Tepsi menüsünden **Çıkış**.
3. Exe'yi ve `%AppData%\AudioSwap` klasörünü sil.

## Kaynaktan derleme

Gereksinim: Windows 10/11, [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0).

```powershell
git clone https://github.com/CenkCey/AudioSwap.git
cd AudioSwap
dotnet run --project AudioSwap
```

Tek dosya exe üretmek için:

```powershell
dotnet publish AudioSwap -c Release -r win-x64 --self-contained false -p:PublishSingleFile=true -p:DebugType=none -o publish
```

### Testler

```powershell
dotnet test AudioSwap.Tests
```

33 test: geçiş mantığı, kısayol ayrıştırma, ayar dosyası, başlangıç kaydı, gerçek kısayol tetiklenmesi
ve gerçek ses cihazlarıyla A → B → A geçişi.

> Entegrasyon testleri gerçek ses sistemini kullanır: en az **iki aktif ses çıkışı** gerekir,
> varsayılan cihaz test sırasında kısa süre değişir ve sonunda eski haline döner.

## Nasıl çalışır?

| Dosya | Görev |
|---|---|
| [`AudioDevices.cs`](AudioSwap/AudioDevices.cs) | Core Audio COM: çıkışları listeler, varsayılanı okur/değiştirir |
| [`Settings.cs`](AudioSwap/Settings.cs) | Ayarlar (JSON) ve A ↔ B geçiş kararı |
| [`Hotkey.cs`](AudioSwap/Hotkey.cs) | Kısayol ayrıştırma ve Win32 `RegisterHotKey` |
| [`AutoStart.cs`](AudioSwap/AutoStart.cs) | `HKCU\...\Run` başlangıç kaydı |
| [`TrayApp.cs`](AudioSwap/TrayApp.cs) | Tepsi simgesi, menü, kısayol bağlantısı |
| [`SettingsWindow.xaml`](AudioSwap/SettingsWindow.xaml) | WPF Fluent ayarlar penceresi |

- Cihazlar `IMMDeviceEnumerator` ile listelenir.
- Varsayılan cihaz, Windows'un belgelenmemiş ama Vista'dan beri kararlı `IPolicyConfig` arayüzüyle
  değiştirilir (EarTrumpet, SoundSwitch gibi araçlar da bunu kullanır).
- Ayarlar `%AppData%\AudioSwap\settings.json` dosyasında; sadece iki cihaz kimliği, kısayol ve
  başlangıç tercihi tutulur.
- Uygulama tek örnek çalışır; ikinci kez açılırsa sessizce kapanır.

## Lisans

[MIT](LICENSE)
