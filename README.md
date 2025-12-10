# Keep Awake Utility (C#)

Fare imlecini çok küçük aralıklarla oynatarak bilgisayarın boşta görünmesini önleyen, Windows odaklı basit bir konsol aracı.

## Hızlı kurulum ve çalışma (Windows)
1) [.NET 8 SDK](https://dotnet.microsoft.com/en-us/download) kurulu olsun.
2) Depo klasöründe aşağıdaki komutları çalıştırın:
   ```bash
   cd src/KeepAwake
   dotnet publish -c Release -r win-x64 -p:PublishSingleFile=true --self-contained false
   ```
3) Çıktı dosyası `bin/Release/net8.0/win-x64/publish/KeepAwake.exe` olarak oluşur.
4) Aracı çalıştırın (Windows masaüstünde):
   ```bash
   KeepAwake.exe --interval 60 --distance 2 --idle-threshold 5
   ```
   - `--interval/-i`: Hareketler arası saniye (varsayılan 60)
   - `--distance/-d`: Sağ-sol piksel hareketi (varsayılan 2)
   - `--idle-threshold/-t`: Kullanıcı girdisi yoksa, en az bu kadar saniye boşta kaldığında hareket etsin (varsayılan 5, 0=her döngüde hareket)
   - `--silent/-s`: Konsola log yazma

## Mac ve Linux için durum
Bu sürüm `user32.dll` kullandığı için yalnızca Windows’ta gerçek mouse hareketi üretir. Mac/Linux’ta koşsa bile imleci oynatmaz. Çoklu platform desteği için bu P/Invoke çağrılarının yerine ilgili işletim sistemlerinin API’leri eklenmelidir.

## Ürüne dönüştürme adımları (özet)
Aşağıdaki hızlı listeyi izleyerek aracı “ürün” hâline getirebilirsiniz:
- **Arka planda çalıştırma**: Windows’ta Görev Zamanlayıcı’ya ya da bir Service Wrapper’a (ör. NSSM) ekleyip oturum açıldığında otomatik başlatın; zamanlamayı “Oturum açıldığında” tetikleyicisine bağlayın.
- **Tepsi (tray) kısayolu**: WPF/WinForms tepsi simgesi ekleyerek Başlat/Durdur ve süre ayarı için küçük bir menü sunun.
- **Ayar dosyası**: `appsettings.json` benzeri bir dosyada interval/distance değerlerini tutun; UI menüsü bu dosyayı güncellesin.
- **Güncelleme ve dağıtım**: `dotnet publish` ile tek dosyalı paket alıp bir zip ya da MSI (WiX/Visual Studio Installer Projects) halinde dağıtın; otomatik güncelleme için Squirrel veya ClickOnce düşünebilirsiniz.
- **Güvenlik ve politika**: Kullanımın kurum politikalarına uygun olduğundan emin olun; araç loglarını düşük seviyede tutup uç noktada antivirüs uyarılarını kontrol edin.

## Bu exe ne zaman aktif olur?
- Aracı çalıştırdığınız anda devreye girer ve konsolda `Ctrl+C` ile kapatabilirsiniz.
- “Ben çalışırken mouse’u rahatsız etmesin” diye varsayılan olarak son 5 saniyede klavye/fare girdisi varsa hareket etmeyi atlar. Bu süreyi `--idle-threshold` ile değiştirin (0 verirseniz her döngüde hareket eder).
- Arka planda sürekli çalışması için Görev Zamanlayıcı’da **Oturum açıldığında** tetikleyicili bir görev oluşturup `KeepAwake.exe`yi hedef gösterin.

## Uygulamayı bilgisayarına alma (en kısa yol)
1. Bu depoyu Windows makinenize indirin veya zip olarak aktarın.
2. Komut satırında `src/KeepAwake` dizinine gidip aşağıdaki komutu çalıştırın:
   ```bash
   dotnet publish -c Release -r win-x64 -p:PublishSingleFile=true --self-contained false
   ```
   - Alternatif: .NET 8 SDK kurulu değilse, Visual Studio’da `dotnet publish` profiliyle Release/`win-x64` için yayımlayın.
3. Çıkan dosya `src/KeepAwake/bin/Release/net8.0/win-x64/publish/KeepAwake.exe` yolunda olur. Bu dosyayı istediğiniz klasöre kopyalayın.
4. Çalıştırmak için dosyaya çift tıklayın ya da bir komut penceresinden `KeepAwake.exe --interval 60 --distance 2 --idle-threshold 5` çağırın.
5. Otomatik başlatmak isterseniz Görev Zamanlayıcı’da yeni görev ekleyip bu exe’yi “Eylem” olarak gösterin; tetikleyiciyi “Oturum açıldığında” yapın.

## Python sürümü hâlâ gerekli mi?
Önceki Python scripti depoda duruyor, ancak C# sürümü Windows’ta yerel API kullandığı için tercih edilen yol budur. Python’a ihtiyacınız yoksa `keep_awake.py` ve `requirements.txt` dosyalarını kullanmayabilirsiniz.
