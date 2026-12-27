using UnityEngine;
using UnityEngine.AI;

namespace Market
{
    [RequireComponent(typeof(Rigidbody))]
    [RequireComponent(typeof(Collider))]
    [RequireComponent(typeof(NavMeshAgent))]
    public class MarketCustomerHareket : MonoBehaviour
    {
        [System.Serializable]
        public class Nokta
        {
            public Transform hedef;
            [Tooltip("Bu noktaya varınca kaç saniye beklesin")]
            public float beklemeSuresi = 0f;
            [Tooltip("Bu noktaya VARINCA ödeme alanı yanıp sönmeye başlasın")]
            public bool varincaYanipSondur = false;
            [Tooltip("Bu noktaya VARINCA raftaki ürün alınsın (silinsin)")]
            public bool varincaUrunuAl = false;
            [Tooltip("Bu noktaya VARINCA ürün geri gelsin (gecikmeyle)")]
            public bool varincaUrunuGeriGetir = false;
            [Tooltip("Ürün kaç saniye sonra tekrar doğsun")]
            public float urunGeriGelmeGecikmesi = 2f;
        }

        enum Durum { Yuruyor, Bekliyor, Kasada, Serviste, Cikiyor, Uzakta }

        [Header("Rota (ilki dışarıdaki başlangıç, sonuncusu kasanın önü)")]
        [SerializeField] Nokta[] path;

        [Header("Kasa")]
        [SerializeField] Transform faceTarget;
        [SerializeField] OdemeAlani odemeAlani;
        [Tooltip("Ürünün kasa üzerinde görüneceği nokta")]
        [SerializeField] Transform kasaUrunNoktasi;
        [Tooltip("Ürün kasaya konduğunda çalınacak ses")]
        [SerializeField] AudioSource kasaUrunSesi;

        [Header("Raf")]
        [Tooltip("Ürünün doğduğu SpawnPad (UrunSpawner script'i olan obje)")]
        [SerializeField] UrunSpawner rafUrunu;
        [Tooltip("Rafın ön yüzünde müşterinin duracağı nokta")]
        [SerializeField] Transform rafOnNoktasi;
        [Tooltip("Rafın arka yüzünde müşterinin duracağı nokta")]
        [SerializeField] Transform rafArkaNoktasi;

        [Header("Görünüm")]
        [Tooltip("Karakterin Visual objesi (gidince gizlenir)")]
        [SerializeField] GameObject visual;
        [Tooltip("Başının üstündeki ilerleme çubuğu (opsiyonel)")]
        [SerializeField] BenzinIstasyonu.WorldProgressBar progressBar;
        [Tooltip("Başının üstündeki \"Tıkla\" ipucu (opsiyonel)")]
        [SerializeField] GameObject hint;
        [Tooltip("Raf boşsa başının üstünde çıkan kızgın yüz")]
        [SerializeField] GameObject kizginIkon;

        [Header("Ayarlar")]
        [SerializeField] float walkSpeed = 1.8f;
        [SerializeField] float turnSpeed = 540f;
        [SerializeField] float baslangicBekleme = 1f;
        [SerializeField] bool tekrarGel = true;
        [SerializeField] float tekrarGelmeSuresi = 5f;

        Durum durum;
        int hedefIndex;
        float bekleSayaci;
        float baslangicSayaci;
        float uzaktaSayaci;
        Collider body;
        bool arkaYuzSecildi;
        bool hazirRafSecildi;
        NavMeshAgent agent;
        bool hedefGonderildi;
        bool yolHatasiBildirildi;
        GameObject alinanUrun;    // raftan aldığım; başka müşterininkiyle karışmasın
        GameObject kasadakiUrun;

        public bool IsWaiting => durum == Durum.Kasada;
        public OdemeAlani Kasa => odemeAlani;

        void Awake()
        {
            Rigidbody rb = GetComponent<Rigidbody>();
            rb.isKinematic = true;
            rb.useGravity = false;
            body = GetComponent<Collider>();
            agent = GetComponent<NavMeshAgent>();
            agent.speed = walkSpeed;
            agent.angularSpeed = turnSpeed;
            agent.updateRotation = false;
            ShowProgress(false);
            ShowHint(false);
            if (kizginIkon != null) kizginIkon.SetActive(false);
        }

        void Start()
        {
            baslangicSayaci = baslangicBekleme;
            GirisiBaslat();
        }

        void Update()
        {
            if (baslangicSayaci > 0f)
            {
                baslangicSayaci -= Time.deltaTime;
                return;
            }

            switch (durum)
            {
                case Durum.Yuruyor:
                    if (MoveTo(AktifHedef().position))
                    {
                        if (hedefIndex == path.Length - 1 && rafUrunu != null && kasadakiUrun == null)
                        {
                            kasadakiUrun = rafUrunu.KasadaUrunGoster(alinanUrun, kasaUrunNoktasi);
                            if (kasadakiUrun != null && kasaUrunSesi != null)
                                kasaUrunSesi.Play();
                        }

                        if (path[hedefIndex].varincaYanipSondur && odemeAlani != null)
                            odemeAlani.YanipSonmeyiBaslat();

                        if (path[hedefIndex].varincaUrunuAl && rafUrunu != null)
                        {
                            if (rafUrunu.HazirUrunlerKullaniliyor)
                            {
                                alinanUrun = rafUrunu.HazirUrunuAl(arkaYuzSecildi);
                                if (alinanUrun == null) alinanUrun = rafUrunu.HazirUrunuAl(!arkaYuzSecildi);
                                if (alinanUrun == null)
                                {
                                    KizginCik();
                                    break;
                                }
                            }
                            else rafUrunu.UrunuAl();
                        }

                        if (path[hedefIndex].varincaUrunuGeriGetir && rafUrunu != null)
                            rafUrunu.GeriGetir(path[hedefIndex].urunGeriGelmeGecikmesi);

                        float bekleme = path[hedefIndex].beklemeSuresi;
                        if (bekleme > 0f)
                        {
                            bekleSayaci = bekleme;
                            durum = Durum.Bekliyor;
                        }
                        else SonrakiNokta();
                    }
                    break;

                case Durum.Bekliyor:
                    transform.rotation = Quaternion.RotateTowards(
                        transform.rotation, AktifHedef().rotation, turnSpeed * Time.deltaTime);
                    bekleSayaci -= Time.deltaTime;
                    if (bekleSayaci <= 0f) SonrakiNokta();
                    break;

                case Durum.Kasada:
                case Durum.Serviste:
                    if (faceTarget != null) TurnTowards(faceTarget.position);
                    break;

                case Durum.Cikiyor:
                    // Ara noktalara uğramadan doğrudan dış noktaya yürü
                    if (MoveTo(path[0].hedef.position))
                        Uzaklas();
                    break;

                case Durum.Uzakta:
                    if (!tekrarGel) break;
                    uzaktaSayaci -= Time.deltaTime * BenzinIstasyonu.Memnuniyet.MusteriCarpani;
                    if (uzaktaSayaci <= 0f) GirisiBaslat();
                    break;
            }
        }

        // ---- Kasa istasyonunun çağırdıkları ----

        public void BeginService()
        {
            if (!IsWaiting) return;
            durum = Durum.Serviste;
            ShowHint(false);
            ShowProgress(true);
            if (progressBar != null) progressBar.SetProgress(0f);
        }

        public void SetServiceProgress(float t)
        {
            if (progressBar != null) progressBar.SetProgress(t);
        }

        public void FinishService()
        {
            if (kasaUrunSesi != null) kasaUrunSesi.Stop();
            if (kasadakiUrun != null)
            {
                Destroy(kasadakiUrun);
                kasadakiUrun = null;
            }
            ShowProgress(false);
            if (odemeAlani != null) odemeAlani.YanipSonmeyiDurdur();
            durum = Durum.Cikiyor;
            hedefGonderildi = false;
            yolHatasiBildirildi = false;
        }

        public void ShowHint(bool on)
        {
            if (hint != null && hint.activeSelf != on) hint.SetActive(on);
        }

        // ---- İç işler ----

        void GirisiBaslat()
        {
            if (path == null || path.Length < 2 || path[0] == null || path[0].hedef == null)
            {
                Debug.LogError("Market müşterisinin başlangıç ve devam rota noktalarını ayarlayın.", this);
                enabled = false;
                return;
            }
            if (!NavMesh.SamplePosition(path[0].hedef.position, out NavMeshHit baslangic, 0.5f, agent.areaMask) ||
                !agent.Warp(baslangic.position))
            {
                Debug.LogError("Market müşterisinin başlangıç noktası NavMesh üzerinde değil. NavMesh ve Path[0] konumunu kontrol edin.", this);
                enabled = false;
                return;
            }
            agent.isStopped = true;
            agent.ResetPath();
            hedefGonderildi = false;
            yolHatasiBildirildi = false;
            hazirRafSecildi = false;
            if (rafUrunu != null && rafUrunu.HazirUrunlerKullaniliyor)
            {
                bool onUygun = rafOnNoktasi != null && rafUrunu.YuzdeUrunVarMi(false);
                bool arkaUygun = rafArkaNoktasi != null && rafUrunu.YuzdeUrunVarMi(true);
                hazirRafSecildi = onUygun || arkaUygun;
                arkaYuzSecildi = arkaUygun && (!onUygun || Random.value < 0.5f);
            }
            transform.rotation = path[0].hedef.rotation;
            SetVisible(true);
            hedefIndex = 0;
            SonrakiNokta();
        }

        Transform AktifHedef()
        {
            if (hazirRafSecildi && path[hedefIndex].varincaUrunuAl)
                return arkaYuzSecildi ? rafArkaNoktasi : rafOnNoktasi;
            return path[hedefIndex].hedef;
        }

        void SonrakiNokta()
        {
            hedefGonderildi = false;
            yolHatasiBildirildi = false;
            hedefIndex++;
            if (hedefIndex >= path.Length)
            {
                hedefIndex = path.Length - 1;
                durum = Durum.Kasada;
                return;
            }
            durum = Durum.Yuruyor;
        }

        // raf boş: hiçbir şey almadan, kasaya uğramadan çıkar
        void KizginCik()
        {
            if (kizginIkon != null) kizginIkon.SetActive(true);
            BenzinIstasyonu.Olaylar.Bildir(BenzinIstasyonu.Olay.MusteriKizdi);
            durum = Durum.Cikiyor;
            hedefGonderildi = false;
            yolHatasiBildirildi = false;
        }

        void Uzaklas()
        {
            if (kizginIkon != null) kizginIkon.SetActive(false);
            if (agent.isOnNavMesh)
            {
                agent.isStopped = true;
                agent.ResetPath();
            }
            SetVisible(false);
            uzaktaSayaci = tekrarGelmeSuresi;
            durum = Durum.Uzakta;
        }

        void SetVisible(bool on)
        {
            if (visual != null) visual.SetActive(on);
            body.enabled = on;   // görünmezken kapıyı açmasın
            if (!on)
            {
                ShowProgress(false);
                ShowHint(false);
            }
        }

        void ShowProgress(bool on)
        {
            if (progressBar != null && progressBar.gameObject.activeSelf != on)
                progressBar.gameObject.SetActive(on);
        }

        bool MoveTo(Vector3 target)
        {
            if (!agent.isOnNavMesh)
            {
                YolHatasi("Müşteri NavMesh üzerinde değil.");
                return false;
            }

            if (!hedefGonderildi)
            {
                agent.isStopped = false;
                if (!agent.SetDestination(target))
                {
                    YolHatasi("Rota hedefine yol isteği gönderilemedi. Hedefi ve NavMesh'i kontrol edin.");
                    return false;
                }
                hedefGonderildi = true;
            }

            if (agent.pathPending) return false;
            if (agent.pathStatus != NavMeshPathStatus.PathComplete)
            {
                YolHatasi("Rota hedefine tam bir yol bulunamadı. Hedefi, engelleri ve NavMesh bağlantılarını kontrol edin.");
                return false;
            }

            if (agent.velocity.sqrMagnitude > 0.001f)
                TurnTowards(transform.position + agent.velocity);

            if (agent.remainingDistance > agent.stoppingDistance + 0.02f) return false;
            agent.isStopped = true;
            agent.ResetPath();
            return true;
        }

        void YolHatasi(string mesaj)
        {
            if (yolHatasiBildirildi) return;
            Debug.LogWarning(mesaj, this);
            yolHatasiBildirildi = true;
        }

        void TurnTowards(Vector3 point)
        {
            Vector3 direction = point - transform.position;
            direction.y = 0f;
            if (direction.sqrMagnitude < 0.0001f) return;
            Quaternion look = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, look, turnSpeed * Time.deltaTime);
        }
    }
}
