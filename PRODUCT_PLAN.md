# Keep Awake Ürünleştirme Yol Haritası

Bu belge, küçük scripti son kullanıcılar için dağıtılabilir bir araca çevirmek için atılacak adımları özetler.

## 1) Temel Ürün Tanımı
- **Amaç:** Kurum ve kişisel cihazlarda "Away" durumuna düşmeyi engelleyen hafif bir arka plan yardımcı programı.
- **Hedef platformlar:** Windows 10/11 ve macOS (Linux opsiyonel).
- **Kısıtlar:** Giriş alanlarına yazı yazmamalı, güvenlik politikalarını ihlal etmemeli, minimum kaynak tüketimi.

## 2) Teknik Geliştirmeler
- **Servis/arka plan modu:**
  - Windows için Task Scheduler veya bir arka plan hizmeti (ör. `pywin32` ile) tanımı.
  - macOS için LaunchAgent plist dosyasıyla otomatik başlatma.
- **Yapı ve paketleme:**
  - `pyproject.toml` ile paket kimliği, CLI entrypoint (`keep-awake`) ve bağımlılıkların tanımı.
  - `pipx` ile kurulabilir paket; son kullanıcılara `pipx install .` veya bağımsız ikili için `pyinstaller`/`briefcase` seçeneği.
- **Konfigürasyon:**
  - Varsayılan aralık/mesafe değerleri için dosya tabanlı (`~/.config/keep-awake/config.toml`) veya UI üzerinden ayarlanabilir yapı.
  - Özel profil: pilde daha uzun aralık, prizde daha kısa aralık.
- **Güvenlik ve hataya dayanıklılık:**
  - Hareket menziline sınır koyma, beklenmedik DPI ölçeklemelerinde güvenli değerler.
  - Otomatik durdurma tuş kombinasyonu ve durum çıktıları için basit logging.

## 3) Kullanıcı Deneyimi
- **Mini tray/menü bar uygulaması:**
  - Windows sistem tepsisi ikonu; macOS menü çubuğu ikonu.
  - Başlat/Durdur, aralık seçimi, hızlı profil değiştirme.
- **İzin ve şeffaflık:**
  - İlk çalıştırmada ne yaptığına dair kısa bilgilendirme ve kullanıcı onayı.
  - Kurum politikaları uyarısı ve etkin/pasif mod durum göstergesi.

## 4) Dağıtım ve Güncelleme
- **İkili dağıtım:**
  - Windows için imzalı `.exe` kurulum paketi (Inno Setup veya MSIX); macOS için imzalı/notarize `.app` veya `.pkg`.
- **Otomatik güncelleme:**
  - Basit sürüm denetimi ve yeni sürümü indirme yönlendirmesi; kurum içi dağıtım için paket depo entegrasyonu (Intune, Jamf).

## 5) Operasyon ve Uyumluluk
- **Gözlem ve destek:**
  - Hata raporu toplama (kullanıcı isteğiyle), temel telemetri kapalı varsayılan.
- **Uyumluluk kontrolü:**
  - Kurum politikalarına uygunluk kontrol listesi, antivirüs/EDR ile çakışma testleri.
  - Lisanslama: açık kaynak mı, kapalı kaynak mı? Seçime göre lisans dosyası ve bildirimler.

## 6) Dokümantasyon ve Onboarding
- **Hızlı başlama:** Adım adım kurulum/çalıştırma kılavuzu, sık sorulan sorular.
- **IT için rehber:** Toplu dağıtım, varsayılan konfig dosyası örnekleri, güncelleme prosedürü.

Bu adımlar tamamlandığında script, son kullanıcıya güvenli ve kolay kurulabilir bir ürün olarak sunulabilir.
