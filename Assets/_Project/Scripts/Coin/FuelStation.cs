using UnityEngine;
using UnityEngine.InputSystem; // Yeni Unity Input System paketini kullanıyoruz

namespace BenzinIstasyonu
{
    /// <summary>
    /// Benzin istasyonu istasyon alanını ve benzin doldurma sürecini yönetir.
    /// Müşteri arabası alana girince durur, oyuncu yaklaşınca UI ipucu çıkar,
    /// 'E' tuşuna basıldığında dolum gerçekleşir ve işlem bitince coin düşer.
    /// </summary>
    public class FuelStation : MonoBehaviour
    {
        [Header("Coin Ayarları")]
        [Tooltip("Doğurulacak Coin Prefabi veya Sahnedeki Coin Şablonu")]
        [SerializeField] private GameObject coinPrefab;

        [Tooltip("Coin'in doğacağı/düşeceği konum (Örn: Coin_Alan_1 Transform'u)")]
        [SerializeField] private Transform coinDropPoint;

        [Header("Mesafe ve Dolum Ayarları")]
        [Tooltip("Oyuncunun 'E' tuşuyla etkileşime girebilmesi için maksimum uzaklığı (metre)")]
        [SerializeField] private float interactionDistance = 4.0f;

        [Tooltip("Benzin dolumunun tamamlanması için gereken süre (saniye)")]
        [SerializeField] private float serveDuration = 2.0f;

        [Header("Personel")]
        [Tooltip("Satın alınınca açılan çalışan; aktifken istasyonu oyuncunun yerine o çalıştırır")]
        [SerializeField] GameObject worker;

        [Header("Tür (benzin ya da şarj)")]
        [SerializeField] string eylem = "Doldur";
        [SerializeField] string eylemSuruyor = "Doluyor";
        [SerializeField] Olay bitinceOlay = Olay.BenzinDoldu;
        [SerializeField] int coinCarpani = 1;

        [Header("Ses")]
        [Tooltip("Klibi dolum sesi, döngülü")]
        [SerializeField] AudioSource ses;
        [SerializeField] AudioClip kizginSes;

        [Header("UI Bildirim Adı")]
        [Tooltip("Sol bildirim listesinde görünecek isim (Örn: Benzin Pompası 1'de coin oluştu)")]
        [SerializeField] private string alertLocationName = "Benzin Pompası 1'de coin oluştu";

        // Durum Değişkenleri (State Variables)
        private bool isCarInZone = false;           // Araba benzin alanında mı?
        private bool isFueling = false;             // Benzin dolumu devam ediyor mu?
        private bool isFueled = false;              // Benzin dolduruldu mu?
        private bool isFinishedForThisCar = false;  // Mevcut arabanın işlemi tamamen bitti mi?
        private float timer = 0f;                   // Dolum süresi sayacı

        // Bileşen ve Nesne Referansları
        private MonoBehaviour carFollower;          // Arabanın yol takip script'i
        private Transform playerTransform;          // Oyuncunun Transform referansı

        /// <summary>Alanda benzin bekleyen bir araba var mı? (Dolum başlamadıysa ve bu araba için işlem bitmediyse)</summary>
        public bool IsCarWaiting => isCarInZone && !isFueling && !isFueled && !isFinishedForThisCar;

        /// <summary>Bu araba şu an hizmet bekliyor mu? (sabır sayacı için)</summary>
        public bool Bekliyor(GameObject araba) => IsCarWaiting && carFollower != null && carFollower.gameObject == araba;

        /// <summary>Sabrı biten müşteri dolum yapmadan gider.</summary>
        public void MusteriyiGonder()
        {
            isFinishedForThisCar = true;
            carFollower.enabled = true;
            ses.PlayOneShot(kizginSes);
        }

        /// <summary>Oyuncunun 'E' ile etkileşime girebileceği mesafe.</summary>
        public float InteractionDistance => interactionDistance;

        private void Start()
        {
            // Sahnedeki oyuncuyu (Player/Karakter) otomatik olarak bul
            GameObject playerObj = GameObject.Find("Player");
            if (playerObj == null) playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj == null) playerObj = GameObject.Find("Karakter");

            if (playerObj != null)
            {
                playerTransform = playerObj.transform;
            }
        }

        /// <summary>
        /// Müşteri arabası benzinliğin Trigger alanına girdiğinde tetiklenir.
        /// </summary>
        private void OnTriggerEnter(Collider other)
        {
            // Bu arabanın işlemi zaten bittiyse tekrar durdurma yapma
            if (isFinishedForThisCar) return;
            if (BaskaPompaninArabasi(other)) return;

            // Gelen nesne 'Vehicle' tag'ine veya 'MusteriArabasi' ismine sahipse
            if (other.CompareTag("Vehicle") || other.name.Contains("MusteriArabasi") || (other.transform.parent != null && other.transform.parent.name.Contains("MusteriArabasi")))
            {
                Debug.Log("🚗 Araba benzinliğe geldi ve durdu.");

                // Arabanın yol takip mekanizmasını pasif hale getirerek durduruyoruz
                carFollower = other.GetComponentInParent<CarPathFollower>();
                if (carFollower == null) carFollower = other.GetComponentInParent<MonoBehaviour>();
                if (carFollower != null)
                {
                    carFollower.enabled = false;
                }

                isCarInZone = true;
                isFueled = false;
            }
        }

        /// <summary>
        /// Araba benzinlik alanından tamamen çıktığında alanı sonraki müşteri için sıfırlar.
        /// </summary>
        private void OnTriggerExit(Collider other)
        {
            if (BaskaPompaninArabasi(other)) return;
            if (other.CompareTag("Vehicle") || other.name.Contains("MusteriArabasi") || (other.transform.parent != null && other.transform.parent.name.Contains("MusteriArabasi")))
            {
                ResetFuelArea();
            }
        }

        // Yönlendirilen araba sadece kendi pompasında durur, yoldaki diğer pompaların içinden geçer
        private bool BaskaPompaninArabasi(Collider other)
        {
            var hedef = other.GetComponentInParent<YakitHedefi>();
            return hedef != null && hedef.hedef != this;
        }

        private void Update()
        {
            // Araba alanda değilse, işlem bittiyse veya benzin zaten dolduysa güncelleme yapma
            if (!isCarInZone || isFueled || isFinishedForThisCar) return;

            // Oyuncu istasyona yeterince yakın mı kontrol et
            bool isPlayerNearby = false;
            if (playerTransform != null)
            {
                float distance = Vector3.Distance(transform.position, playerTransform.position);
                if (distance <= interactionDistance)
                {
                    isPlayerNearby = true;
                }
            }

            // Pompacı varsa kendisi başlatır; yoksa oyuncu yakındayken tuş girdisini dinle
            bool hasWorker = worker != null && worker.activeInHierarchy;
            if ((isPlayerNearby || hasWorker) && !isFueling)
            {
                if (hasWorker || IsEPressed())
                {
                    StartFueling();
                }
            }

            // Dolum süreci devam ediyorsa zamanlayıcıyı ilerlet
            if (isFueling)
            {
                timer += Time.deltaTime;
                if (timer >= serveDuration)
                {
                    CompleteFueling();
                }
            }
        }

        /// <summary>Dolum çubuğu ve [E] ipucu.</summary>
        private void OnGUI()
        {
            if (isFinishedForThisCar || !isCarInZone) return;
            Vector3 yer = transform.position + Vector3.up * 4f;
            if (isFueling) InteractHint.DrawProgress(yer, timer / serveDuration, eylemSuruyor);
            else if (playerTransform != null && Vector3.Distance(transform.position, playerTransform.position) <= interactionDistance)
                InteractHint.Draw(yer, "[E] " + eylem);
        }

        /// <summary>
        /// Yeni Input System paketiyle klavye veya fare girdisini kontrol eder.
        /// </summary>
        private bool IsEPressed()
        {
            if (Time.timeScale == 0f) return false; // gün sonu, menü ya da ağaç açık
            if (Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame) return true;
            if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame) return true;
            return false;
        }

        /// <summary>
        /// Benzin dolum sürecini başlatır.
        /// </summary>
        private void StartFueling()
        {
            isFueling = true;
            timer = 0f;
            ses.Play();
            Debug.Log("⛽ Benzin dolumu BAŞLADI!");
        }

        /// <summary>
        /// Benzin dolumu tamamlandığında çalışır, coin düşürür ve arabayı hareket ettirir.
        /// </summary>
        private void CompleteFueling()
        {
            isFueling = false;
            isFueled = true;
            ses.Stop();
            isFinishedForThisCar = true; // Bu araba için işlem tamamlandı

            Debug.Log("✅ Benzin DOLDU! Coin düşürülüyor...");

            Olaylar.Bildir(bitinceOlay);

            // Coin doğurma işlemini çağır
            SpawnCoin();

            // Arabanın yol takibini tekrar aktif ederek gitmesini sağla
            if (carFollower != null)
            {
                carFollower.enabled = true;
            }
        }

        /// <summary>
        /// Benzin dolumu bitince coin nesnesini sahnede oluşturur (Instantiate).
        /// </summary>
        private void SpawnCoin()
        {
            GameObject createdCoin = null;

            if (coinPrefab != null && coinDropPoint != null)
            {
                createdCoin = Instantiate(coinPrefab, coinDropPoint.position, Quaternion.identity);
                createdCoin.SetActive(true);
                ApplyDayEvent(createdCoin);
            }
            else if (coinDropPoint != null)
            {
                // Prefab atanmadıysa sahnede hazır bulunan noktayı kopyalar
                createdCoin = Instantiate(coinDropPoint.gameObject, coinDropPoint.position, Quaternion.identity);
                createdCoin.SetActive(true);
                ApplyDayEvent(createdCoin);
            }
        }


        // zam günü, VIP ya da aceleci müşteri: coin değeri katlanır
        private void ApplyDayEvent(GameObject coin)
        {
            CoinPickup pickup = coin.GetComponent<CoinPickup>();
            if (pickup == null) return;
            pickup.Value *= coinCarpani * DayEvents.TakeFuelMultiplier();
            if (carFollower != null && carFollower.TryGetComponent(out OzelMusteri musteri)) pickup.Value *= musteri.CoinCarpani;
        }

        /// <summary>
        /// Yeni araba geldiğinde kullanılmak üzere benzinlik durum değişkenlerini sıfırlar.
        /// </summary>
        public void ResetFuelArea()
        {
            if (isFueling) ses.Stop();
            isCarInZone = false;
            isFueling = false;
            isFueled = false;
            isFinishedForThisCar = false;
            timer = 0f;
        }
    }
}