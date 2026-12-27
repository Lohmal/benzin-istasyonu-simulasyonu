using UnityEngine;

namespace Market
{
    /// <summary>
    /// Müşteri gibi markete girer, raflardan ürün alır ve ödemeden çıkar. Güvenlik kapısı ötene kadar
    /// hırsız olduğu belli olmaz: maskesi, çuvalı ve rozeti o an ortaya çıkar, sopa ve bekçi de o zaman işler.
    /// </summary>
    public class MarketThief : Thief
    {
        [SerializeField] float insideSpeed = 2.4f;
        [SerializeField] float runSpeed = 3.3f;     // kapı ötünce; oyuncu ve bekçi yetişebilsin
        [Tooltip("Bir ürünün satış fiyatı: yakalanınca bu kadarı geri gelir")]
        [SerializeField] int itemValue = 20;
        [SerializeField] float lookTime = 1.5f;     // her rafın önünde oyalanma
        [Tooltip("Kapı ötene kadar gizli duran parçalar")]
        [SerializeField] GameObject[] hiddenUntilAlarm;

        const int MaxItems = 3;
        const float StepLimit = 20f; // yolda takılırsa sonraki adıma geçer

        enum Step { Enter, Shelf, Look, Leave }

        UrunSpawner shelves;
        GuvenlikKapisi gate;
        Vector3 inside, goal;
        Transform face;
        Step step;
        float stepTime;

        protected override string EscapeText => "Hırsız " + stolenCoins + " ürünle kaçtı!";

        public void Setup(UrunSpawner newShelves, GuvenlikKapisi newGate, Transform insidePoint, Transform[] newExits)
        {
            shelves = newShelves;
            gate = newGate;
            inside = insidePoint.position;
            exits = newExits;
            agent.speed = insideSpeed;
            foreach (GameObject go in hiddenUntilAlarm) go.SetActive(false);
            Go(Step.Enter, inside);
        }

        protected override void Think()
        {
            if (escaping)
            {
                base.Think();
                return;
            }

            stepTime += Time.deltaTime;
            bool there = FlatDistance(goal) < 0.9f || stepTime > StepLimit;
            switch (step)
            {
                case Step.Enter:
                    if (there) NextShelf();
                    break;
                case Step.Shelf:
                    if (there) Go(Step.Look, transform.position);
                    break;
                case Step.Look:
                    Vector3 look = face.parent.parent.position - transform.position;
                    look.y = 0f;
                    transform.rotation = Quaternion.RotateTowards(transform.rotation, Quaternion.LookRotation(look), 360f * Time.deltaTime);
                    if (stepTime < lookTime) break;
                    if (shelves.UrunAl(face) != null)
                    {
                        stolenCoins++;
                        stolenValue += itemValue;
                    }
                    if (stolenCoins < MaxItems) NextShelf();
                    else Go(Step.Leave, gate.transform.position + Vector3.back * 3f);
                    break;
                case Step.Leave:
                    // kapı çizgisini dışarı doğru geçti
                    if (transform.position.z < gate.transform.position.z) Alarm();
                    break;
            }
        }

        void NextShelf()
        {
            face = shelves.DoluYuz(new System.Collections.Generic.List<Transform> { face });
            if (face == null) Go(Step.Leave, gate.transform.position + Vector3.back * 3f); // raflar boş
            else
            {
                Vector3 p = shelves.DurmaNoktasi(face);
                p.y = inside.y;
                Go(Step.Shelf, p);
            }
        }

        void Go(Step next, Vector3 target)
        {
            step = next;
            stepTime = 0f;
            goal = target;
            agent.SetDestination(target);
        }

        void Alarm()
        {
            if (stolenCoins == 0)
            {
                Destroy(gameObject); // hiçbir şey alamadan çıktı
                return;
            }
            foreach (GameObject go in hiddenUntilAlarm) go.SetActive(true);
            gameObject.tag = "Thief";
            label.text = stolenCoins + " ürün";
            walkSpeed = runSpeed;
            gate.Ot(this);
            Say("Hırsız ödemeden kaçıyor!");
            RunAway();
        }
    }
}
