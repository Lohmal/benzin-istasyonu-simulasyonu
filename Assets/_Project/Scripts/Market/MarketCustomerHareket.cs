using System.Collections.Generic;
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
        }

        enum Durum { Yuruyor, Bekliyor, Sirada, Kasada, Serviste, Cikiyor, Uzakta }

        [Header("Rota (ilki dışarıdaki başlangıç, sonuncusu kasanın önü)")]
        [SerializeField] Nokta[] path;

        [Header("Kasa")]
        [SerializeField] Transform faceTarget;
        [SerializeField] OdemeAlani odemeAlani;
        [Tooltip("Ürünün kasa üzerinde görüneceği nokta")]
        [SerializeField] Transform kasaUrunNoktasi;
        [Tooltip("Ürün kasaya konduğunda çalınacak ses")]
        [SerializeField] AudioSource kasaUrunSesi;

        [Tooltip("Kasa doluyken arkadaki müşterinin duracağı yer, öndekine göre")]
        [SerializeField] Vector3 siraAdimi = new Vector3(-1.4f, 0f, 0.5f);

        [Header("Raf")]
        [Tooltip("Marketin ortak stoğu; müşteri ürünü olan raflardan birini seçer")]
        [SerializeField] UrunSpawner rafUrunu;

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
        float uzaktaSayaci;
        Collider body;
        Transform rafYuzu;        // alışveriş yapacağım raf yüzü
        Vector3 rafNoktasi;
        NavMeshAgent agent;
        bool hedefGonderildi;
        bool yolHatasiBildirildi;
        GameObject alinanUrun;    // raftan aldığım; başka müşterininkiyle karışmasın
        GameObject kasadakiUrun;

        // her kasanın sırası: kasaya yürüyen ve bekleyen müşteriler, en öndeki 0
        static readonly Dictionary<OdemeAlani, List<MarketCustomerHareket>> siralar = new Dictionary<OdemeAlani, List<MarketCustomerHareket>>();
        int gidilenSira;

        List<MarketCustomerHareket> Sira
        {
            get
            {
                if (!siralar.TryGetValue(odemeAlani, out var sira)) siralar[odemeAlani] = sira = new List<MarketCustomerHareket>();
                return sira;
            }
        }

        public static MarketCustomerHareket SiraBasi(OdemeAlani kasa) =>
            kasa != null && siralar.TryGetValue(kasa, out var sira) && sira.Count > 0 ? sira[0] : null;

        void OnDisable() => Sira.Remove(this);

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
            Uzaklas();
            uzaktaSayaci = baslangicBekleme;
        }

        void Update()
        {
            switch (durum)
            {
                case Durum.Yuruyor:
                    if (!hedefGonderildi && hedefIndex == path.Length - 1) gidilenSira = Sira.IndexOf(this);
                    Vector3 kayma = hedefIndex == path.Length - 1 ? siraAdimi * gidilenSira : Vector3.zero;
                    if (MoveTo(HedefYeri() + kayma))
                    {
                        if (hedefIndex == path.Length - 1 && gidilenSira > 0)
                        {
                            durum = Durum.Sirada;
                            break;
                        }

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
                            alinanUrun = rafUrunu.UrunAl(rafYuzu);
                            if (alinanUrun == null)
                            {
                                // ben gelene kadar bitmiş: başka rafa bak, hiçbirinde yoksa kız
                                if (rafUrunu.Stok > 0) RafSec();
                                else KizginCik();
                                break;
                            }
                        }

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
                    if (path[hedefIndex].varincaUrunuAl && rafYuzu != null) TurnTowards(rafYuzu.parent.parent.position);
                    bekleSayaci -= Time.deltaTime;
                    if (bekleSayaci <= 0f) SonrakiNokta();
                    break;

                case Durum.Sirada:
                    if (faceTarget != null) TurnTowards(faceTarget.position);
                    if (Sira.IndexOf(this) < gidilenSira)
                    {
                        // öndeki gitti, bir adım ilerle
                        durum = Durum.Yuruyor;
                        hedefGonderildi = false;
                    }
                    break;

                case Durum.Kasada:
                case Durum.Serviste:
                    if (faceTarget != null) TurnTowards(faceTarget.position);
                    break;

                case Durum.Cikiyor:
                    // Ara noktalara uğramadan doğrudan dış noktaya yürü
                    // kapıda aynı noktaya itişmesinler, dışarı çıkmış olması yeter
                    Vector3 kapi = path[0].hedef.position - transform.position;
                    kapi.y = 0f;
                    if (MoveTo(path[0].hedef.position) || kapi.sqrMagnitude < 1.4f)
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
            Sira.Remove(this);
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
            agent.enabled = true;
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
            transform.rotation = path[0].hedef.rotation;
            SetVisible(true);
            hedefIndex = 0;
            SonrakiNokta();
        }

        Vector3 HedefYeri() => path[hedefIndex].varincaUrunuAl ? rafNoktasi : path[hedefIndex].hedef.position;

        // ürünü olan raflardan birine yönelir; hiç yoksa her zamanki rafın önüne gidip boş olduğunu görür
        void RafSec()
        {
            rafYuzu = null; // kendi eski rafım beni engellemesin
            var mesgul = new List<Transform>();
            foreach (var m in transform.parent.GetComponentsInChildren<MarketCustomerHareket>()) mesgul.Add(m.rafYuzu);
            rafYuzu = rafUrunu.DoluYuz(mesgul);
            rafNoktasi = rafYuzu != null ? rafUrunu.DurmaNoktasi(rafYuzu) : path[hedefIndex].hedef.position;
            rafNoktasi.y = transform.position.y; // market zemini: altındaki istasyon zemininin NavMesh'i seçilmesin
            hedefGonderildi = false;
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
            if (path[hedefIndex].varincaUrunuAl) RafSec();
            else rafYuzu = null;
            if (hedefIndex == path.Length - 1) Sira.Add(this);
            durum = Durum.Yuruyor;
        }

        // raf boş: hiçbir şey almadan, kasaya uğramadan çıkar
        void KizginCik()
        {
            if (kizginIkon != null) kizginIkon.SetActive(true);
            BenzinIstasyonu.Olaylar.Bildir(BenzinIstasyonu.Olay.MusteriKizdi);
            rafYuzu = null;
            durum = Durum.Cikiyor;
            hedefGonderildi = false;
            yolHatasiBildirildi = false;
        }

        void Uzaklas()
        {
            if (kizginIkon != null) kizginIkon.SetActive(false);
            agent.enabled = false; // görünmezken kapının önünü tıkamasın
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
            // market zemininde üst üste birkaç NavMesh var, varılabilen yol da "yarım" görünebiliyor; ucu hedefe yetiyorsa sorun yok
            Vector3 eksik = agent.pathEndPosition - target;
            eksik.y = 0f;
            if (agent.pathStatus != NavMeshPathStatus.PathComplete && eksik.sqrMagnitude > 0.25f)
            {
                YolHatasi("Rota hedefine tam bir yol bulunamadı. Hedefi, engelleri ve NavMesh bağlantılarını kontrol edin.");
                return false;
            }

            if (agent.velocity.sqrMagnitude > 0.001f)
                TurnTowards(transform.position + agent.velocity);

            float kalan = agent.remainingDistance;
            // raf önü kalabalıksa tam noktaya itişmesin, yakınında durmuşsa yeter
            bool yaninda = path[hedefIndex].varincaUrunuAl && durum == Durum.Yuruyor && kalan < 0.8f && agent.velocity.sqrMagnitude < 0.01f;
            if (kalan > agent.stoppingDistance + 0.02f && !yaninda) return false;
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
