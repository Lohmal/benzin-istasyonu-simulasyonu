# Benzin İstasyonu Simülasyonu

## Depo (Tibet)

Kamyondan gelen koliler yükleme rampasına düşüyor, oyuncu bunları alıp markete taşıyor.

### Kontroller
- **E**: koliyi al (sadece kolinin yanındayken)
- **G**: koliyi önüne bırak
- **E** (düğmenin yanında): kepengi aç/kapat

### Feel notes
- **Otomatik alma yerine E:** yanından geçerken koli kafamıza çıkıyordu, üç koli yan yanayken hangisini alacağımızı seçemiyorduk.
- **G yere koyuyor, yağ fırlatıyor:** G bilerek yapılan bir hareket, o yüzden koli sakin bir şekilde önümüze konuyor. Yağ ise kaza, orada koli arkaya fırlıyor.
- **Put down distance 1.1:** daha azında koli karakterin içine giriyordu, daha fazlasında çok uzağa düşüyordu.
- **Tekrar alma bekleme süresi 0.5 sn:** bırakır bırakmaz yanlışlıkla tekrar alınmasın diye.

### Balance notes
| Ayar | Değer | Neden |
|---|---|---|
| Koli yenilenme süresi | 5 sn | daha azında rampa hiç boşalmıyordu, acele etmeye gerek kalmıyordu |
| Ağır koli ihtimali | %30 | çoğu koli hafif, ağır olan arada geliyor ve fark ediliyor |
| Ağır koli hızı | ×0.55 | yavaşlık hissediliyor ama ceza gibi değil |
| Ağır koli zıplaması | ×0.3 | 1.5 m yerine yaklaşık 0.45 m, sadece küçük bir hop |
| Ağır koli boyutu | ×1.2 | renk tek başına yetmiyor, büyük olunca ağır olduğu anlaşılıyor |

Karakter CharacterController kullandığı için ağırlığı mass ile değil, PlayerMovement'taki SpeedMultiplier ve JumpMultiplier çarpanlarıyla veriyoruz. Normalde 1 oluyorlar, sadece ağır koli taşırken düşüyorlar.

### Enemy rules: Depo faresi
- **Ne istiyor:** elindeki koliyi. Elin boşsa seni umursamıyor, deponun içinde ve rampanın etrafında dolaşıyor.
- **Ne zaman kovalıyor:** elinde koli varken 6 m'den yakına gelirsen.
- **Ne zaman vazgeçiyor:** 10 m'den uzaklaşırsan ya da koliyi bırakırsan. İki ayrı mesafe var, tek mesafe olsaydı sınırda sürekli kovala/bırak yapıp titriyordu.
- **Değerse:** koli düşüyor, fare en yakın deliğe kaçıp kayboluyor.
- **Kepenk:** kapalıyken fare kapıdan geçemiyor (NavMesh Obstacle kapıyı kesiyor), açılınca içeri dışarı gidip gelebiliyor.
- Fare depo zemininde ayrı bir NavMesh kullanıyor (ajan tipi DepoFaresi). Sahnedeki Ground NavMesh'i depo duvarlarını bilmediği için onu kullansaydı duvarların içinden geçerdi.

### Difficulty notes
Gün 240 sn. Dalgalar önce artıyor, aralarda sabit kalıyor (rise, then hold). Her dalga ortada yazı ve sesle duyuruluyor.

| Dalga | Zaman | Fare | Hız (m/s) |
|---|---|---|---|
| 1 | 0:20 | 1 | 2.5 |
| 2 | 1:20 | 1 | 3.0 |
| 3 | 2:30 | 2 | 3.6 |

Oyuncunun hızı 6, ağır koliyle 3.3. Son dalgadaki fareler ağır koli taşıyandan hızlı: geç saatte ağır koli almak riskli ama daha çok coin veriyor.

Three-Round Test (teslimat sayısı, 0:00–1:20 / 1:20–2:40 / 2:40–4:00):
- Tur 1: ... / ... / ...
- Tur 2: ... / ... / ...
- Tur 3: ... / ... / ...
- Değiştirdiğim: ...

### Kaynaklar
- Fare modeli: "Low Poly Rat", Mathilde_Lea, OpenGameArt (CC-BY 4.0): https://opengameart.org/node/141195

### Playtest
- Oyuncu: ...
- 2 dakikada hafif / ağır: ... / ...
- "Neden onu aldın?": ...
