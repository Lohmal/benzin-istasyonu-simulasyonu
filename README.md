# Benzin İstasyonu Simülasyonu

Low-poly bir işletme oyunu. Küçük bir benzin istasyonuyla başlıyorsun; arabalara benzin doldurup coin kazanıyor, kazandığınla marketi, kafeyi, otoparkı ve oto yıkamayı açıyorsun. Başta her işi kendin yapıyorsun, personel aldıkça istasyon kendi kendine dönmeye başlıyor.

## Nasıl oynanır?

1. Pompaya gelen arabaya benzin doldur, yere düşen coinleri topla.
2. **Tab** ile geliştirme ağacını aç, önce **Market ve Depo**'yu al.
3. Depodan koli taşıyıp marketin raflarını doldur, kasada müşteriye bak.
4. Coin biriktikçe yeni alanlar, personel ve yükseltmeler al.
5. Müşteriyi bekletme, hırsızları yakala, yıldızını yüksek tut.

## Alanlar

- **Benzinlik:** arabalar pompaya geliyor, doldurunca ödüyorlar. Üç pompaya kadar büyüyor.
- **Market:** müşteriler raftan ürün alıp kasada ödüyor. Raflar en fazla 24 ürün alıyor ve kendiliğinden dolmuyor; raf boşsa müşteri kızıp çıkıyor.
- **Depo:** marketin kolileri burada. Normal koli 3, ağır koli 6 ürün koyuyor ama ağır koliyle yavaş yürüyorsun. Yoldaki yağa koliyle basarsan hepsini düşürürsün; elin boşken **E**'ye basılı tutup temizleyebilirsin.
- **Kafe:** müşteriler sıraya girip sipariş veriyor.
- **Otopark:** arabalar bariyerden girip park ediyor ve coin bırakıyor.
- **Oto yıkama:** arabalar fırçalardan geçiyor, para yıkama kasasında birikiyor.
- **Elektrikli şarj:** elektrikli araçlar için üç yer.

## Kontroller

| Tuş | Ne yapar |
|---|---|
| **WASD** / ok tuşları / yere tıklama | yürü |
| **Space** | zıpla |
| **E** | koli al, benzin doldur, müşteriye bak, kepengi aç |
| **F** | sopayı salla, hırsıza vur |
| **G** | koliyi önüne bırak |
| **Tab** | geliştirme ağacı |
| **Esc** | duraklat, ayarlar (ses, grafik, tam ekran/pencere ve çözünürlük) |

## Oyunda neler var?

- **Gün:** bir gün 4 dakika sürüyor, sonuna doğru hava kararıyor. Her gün üç görev çıkıyor, ödülü bitince hemen geliyor.
- **Yıldız:** iyi hizmette artıyor; kızan müşteri, kaçan hırsız ve çakmaklı adam düşürüyor. Yıldız yükseldikçe daha çok müşteri geliyor.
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

## Geliştiriciler için

### Çalıştırma

1. Repoyu klonla, Unity Hub'dan **6000.3.25f1** ile aç.
2. `Assets/Scenes/SampleScene.unity` sahnesini aç.
3. Play'e bas, ana menüden **Oyna** de.

Play'e basmadan bütün alanlar açık görünür, bu normal. Kilitler oyun başlayınca devreye girer.

### Test ve kayıt

Kayıt her bilgisayarda ayrı tutuluyor (PlayerPrefs), repoya gitmiyor. Unity'nin üst menüsünde **Benzin İstasyonu** altında iki test komutu var. Play kapalıyken kullan:

- **Kaydı Sil (sıfırdan başla):** ses ayarları dahil her şeyi sıfırlar.
- **Tüm Alanları Aç (test):** ağaçtaki her şeyi alınmış sayar.

### Ekip kuralları

- Çalışmaya başlamadan ve PR açmadan önce main'i kendi dalına çek: `git pull origin main`.
- Değişikliği mümkünse sahnede değil, kendi bölgenin prefab'ında yap (`Assets/_Project/Prefabs/Zones`). Hepimiz aynı sahne dosyasını değiştirince çakışıyor.
- Bir bölgeye sadece satın alınınca çalışması gereken bir şey eklersen, sahnede `SatinAlma` altındaki ilgili `Pad_...` objesinin **Unlocks** listesine de ekle. Yoksa bölge kilitliyken de çalışır.
- Ağaca yeni bir şey eklemek için oradaki bir `Pad_...` objesini çoğalt; **Id** alanı benzersiz olsun.
- E ya da tıklama ile çalışan yeni kod, oyun duraklatılmışken (`Time.timeScale == 0`) bir şey yapmamalı.
- Renkler: sarı etkileşimli, yeşil hedef, kırmızı tehlike, gri yapı.

Kodlar `Assets/_Project/Scripts` altında bölgelere göre ayrılı: `Coin` (pompa ve şarj), `Market`, `Cafe`, `Depo`, `Carry` (koli taşıma), `Otopark`, `OtoYikama`, `Yol`, `Player`, `UI`, `Core` (coin, gün, görev, yıldız, satın alma).
