# Benzin İstasyonu Simülasyonu

Küçük bir benzin istasyonunu büyüttüğün low-poly bir işletme oyunu. Arabalara benzin doldur, marketi ve kafeyi işlet, kazandığın coinlerle yeni alanlar aç ve personel al.

Unity **6000.3.25f1**, URP.

## Çalıştırma

1. Repoyu klonla, Unity Hub'dan **6000.3.25f1** ile aç.
2. `Assets/Scenes/SampleScene.unity` sahnesini aç.
3. Play'e bas, ana menüden **Oyna** de.

Play'e basmadan bütün alanlar açık görünür, bu normal. Kilitler oyun başlayınca devreye girer.

## Kontroller

| Tuş | Ne yapar |
|---|---|
| **WASD** / ok tuşları / yere tıklama | yürü |
| **Space** | zıpla |
| **E** | koli al, benzin doldur, müşteriye bak, kepengi aç, hırsıza vur |
| **G** | koliyi önüne bırak |
| **Tab** | geliştirme ağacı |
| **Esc** | duraklat, ayarlar |

## Oynanış

- **Gün:** bir gün 4 dakika sürüyor, sonuna doğru hava kararıyor. Her gün üç görev çıkıyor, ödülü bitince hemen geliyor.
- **Yıldız:** iyi hizmette artıyor; kızan müşteri, kaçan hırsız ve çakmaklı adam düşürüyor. Yıldız yükseldikçe daha çok müşteri geliyor.
- **Market stoku:** raflar en fazla 24 ürün alıyor ve kendiliğinden dolmuyor. Raf boşsa müşteri kızıp çıkıyor.
- **Özel müşteriler:** VIP 3 kat ödüyor. Aceleci 2 kat ödüyor ama 20 saniye bekliyor.
- **Hırsızlar:** otoparkta yerdeki coinleri, markette ürünleri çalıyorlar. Markettekini kapıdaki güvenlik kapısı ötünce fark edersin. Sopayla vurursan çalınan geri gelir ve ödül alırsın, bekçi yakalarsa sadece çalınan geri gelir.
- **Çakmaklı adam:** benzinlikte çakmak yakıyor, yanına gidip **E** ile gönder.
- **Kıyafetler:** ana menüden şapka, tişört rengi ve sopa alınıyor.

## Geliştirme ağacı

Bütün alanlar, personel ve yükseltmeler **Tab** ile açılan ağaçtan alınıyor. Düğmeye basılı tuttukça coin akıyor.

| Önce bu gerekli | Açılanlar (coin) |
|---|---|
| (başlangıç) | Market ve Depo 80 |
| Market ve Depo | Ek Pompa 90, Cafe 150, Pompacı 60, Kasiyer 120, Depo Görevlisi 200, Market Bekçisi 200, Hızlı Ayakkabı 100, İki Koli Taşı 120 |
| Ek Pompa | Pompacı 2 120, Üçüncü Pompa 320 |
| Üçüncü Pompa | Pompacı 3 160, Elektrikli Şarj 380 |
| Elektrikli Şarj | Şarj Görevlisi 180 |
| Cafe | Barista 180, Otopark 250 |
| Otopark | Bekçi 220, Oto Yıkama 350 |
| Oto Yıkama | Yıkama Makinesi 400 |
| Kasiyer | Kasiyer 2 160 |
| Depo Görevlisi | Hızlı Depocu 140 |
| Hızlı Depocu | Çok Hızlı Depocu 260 |
| Hızlı Ayakkabı | Koşu Ayakkabısı 300 |
| İki Koli Taşı | Üç Koli Taşı 260 |

## Test ve kayıt

Kayıt her bilgisayarda ayrı tutuluyor (PlayerPrefs), repoya gitmiyor. Unity'nin üst menüsünde **Benzin İstasyonu** altında iki test komutu var. Play kapalıyken kullan:

- **Kaydı Sil (sıfırdan başla):** ses ayarları dahil her şeyi sıfırlar.
- **Tüm Alanları Aç (test):** ağaçtaki her şeyi alınmış sayar.

## Ekip için

- Çalışmaya başlamadan ve PR açmadan önce main'i kendi dalına çek: `git pull origin main`.
- Değişikliği mümkünse sahnede değil, kendi bölgenin prefab'ında yap (`Assets/_Project/Prefabs/Zones`). Hepimiz aynı sahne dosyasını değiştirince çakışıyor.
- Bir bölgeye sadece satın alınınca çalışması gereken bir şey eklersen, sahnede `SatinAlma` altındaki ilgili `Pad_...` objesinin **Unlocks** listesine de ekle. Yoksa bölge kilitliyken de çalışır.
- Ağaca yeni bir şey eklemek için oradaki bir `Pad_...` objesini çoğalt; **Id** alanı benzersiz olsun.
- E ya da tıklama ile çalışan yeni kod, oyun duraklatılmışken (`Time.timeScale == 0`) bir şey yapmamalı.
- Renkler: sarı etkileşimli, yeşil hedef, kırmızı tehlike, gri yapı.

Kodlar `Assets/_Project/Scripts` altında bölgelere göre ayrılı: `Coin` (pompa ve şarj), `Market`, `Cafe`, `Depo`, `Carry` (koli taşıma), `Otopark`, `OtoYikama`, `Yol`, `Player`, `UI`, `Core` (coin, gün, görev, yıldız, satın alma).

## Depo (Tibet)

Koliler deponun içinde bekliyor, oyuncu bunları alıp markete taşıyor. Normal koli rafa 3, ağır koli 6 ürün koyuyor. Depo Görevlisi alınınca normal kolileri o taşıyor.

Markete giden yolda arada bir yağ birikiyor: koliyle basan elindekilerin hepsini düşürüyor, eli boş olan **E**'ye basılı tutup temizliyor.

### Feel notes
- **Otomatik alma yerine E:** yanından geçerken koli kafamıza çıkıyordu, üç koli yan yanayken hangisini alacağımızı seçemiyorduk.
- **G yere koyuyor, yağ fırlatıyor:** G bilerek yapılan bir hareket, o yüzden koli sakin bir şekilde önümüze konuyor. Yağ ise kaza, orada koli arkaya fırlıyor.
- **Put down distance 1.1:** daha azında koli karakterin içine giriyordu, daha fazlasında çok uzağa düşüyordu.
- **Tekrar alma bekleme süresi 0.5 sn:** bırakır bırakmaz yanlışlıkla tekrar alınmasın diye.

### Balance notes
| Ayar | Değer | Neden |
|---|---|---|
| Koli yenilenme süresi | 5 sn | daha azında koli yeri hiç boşalmıyordu, acele etmeye gerek kalmıyordu |
| Koli yerleri | 3 normal, 2 ağır | hangisini alacağını oyuncu seçiyor: hızlı ve az ya da yavaş ve çok |
| Ağır koli hızı | ×0.55 | yavaşlık hissediliyor ama ceza gibi değil |
| Ağır koli zıplaması | ×0.3 | 1.5 m yerine yaklaşık 0.45 m, sadece küçük bir hop |
| Ağır koli boyutu | ×1.2 | renk tek başına yetmiyor, büyük olunca ağır olduğu anlaşılıyor |

Karakter CharacterController kullandığı için ağırlığı mass ile değil, PlayerMovement'taki SpeedMultiplier ve JumpMultiplier çarpanlarıyla veriyoruz. Normalde 1 oluyorlar, sadece ağır koli taşırken düşüyorlar.

### Playtest
- Oyuncu: ...
- 2 dakikada hafif / ağır: ... / ...
- "Neden onu aldın?": ...
