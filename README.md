# Masaüstü uygulaması

1. Bir kez **.NET 8 SDK** kur: https://dotnet.microsoft.com/download/dotnet/8.0
2. `masaustu\derle.bat` dosyasına çift tıkla. İlk derlemede paketler indirilir.
3. Oluşan `masaustu\dist\YaziliOkuyucu.exe` tek dosyadır; istediğin yere kopyalayıp çalıştırabilirsin.

Kullanım:
- **Sınıflar → + Öğrenci ekle**: sınıf, numara, ad soyad; "Kaydet ve yenisi" ile art arda giriş. Yazılan sınıf yoksa oluşturulur.
- **Sınıflar → Toplu yükle**: Excel (.xlsx) / CSV / yapıştır. Sütunlar `Sınıf; No; Ad Soyad`. e-Okul listeleri de tanınır.
- **Yazılılar → Yeni yazılı**: oluşturucudaki ayarlarla aynı numara hanesi, soru sayısı ve puanlar.
- Yazılıyı aç → **Kağıt çıktısı…**: okuyucu alanı bu yazılının ayarlarıyla çizilir. Soru PDF'lerini/görsellerini ekle,
  ön ve tamamen boş arka sayfada sürükleyip boyutlandır. **Yazdır / PDF** ("Microsoft Print to PDF") ya da 300 dpi PNG.
- Yazılıyı aç → **Kağıtları oku…** ya da PDF/görselleri pencereye **sürükle-bırak**.
  Tarayıcıdan ya da Google Drive "Tara" ile alınmış çok sayfalı PDF'lerin her sayfası ayrı okunur.
  Kontrol ekranında **Enter** = kaydet ve sıradaki. "Emin olunanları sormadan kaydet" işaretlenirse
  numarası listede olan ve tüm puanları güvenle okunan kağıtlar onaysız kaydedilir.
- **Analiz**: okul geneli / sınıf; soru başarısı ve düşük alanlar, sınıf karşılaştırması, puan dağılımı, öğrenci × soru tablosu.
- **Rapor (txt)**: tüm sınıflar ya da tek sınıf.

Veriler `%LOCALAPPDATA%\YaziliOkuyucu\veri.json` dosyasında durur (yan menünün altında yazar).
