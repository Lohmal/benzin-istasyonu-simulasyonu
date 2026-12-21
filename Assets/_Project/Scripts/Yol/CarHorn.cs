using UnityEngine;
using UnityEngine.Audio;

namespace BenzinIstasyonu
{
    /// <summary>
    /// Oyuncu arabanın önüne çıkınca araba korna çalar ve fren yapar; yol açılınca tekrar hızlanır.
    /// Tam durmaz: oyuncu çekilmezse araba yavaşça çarpar.
    /// </summary>
    [RequireComponent(typeof(CarPathFollower))]
    public class CarHorn : MonoBehaviour
    {
        [Header("Görme")]
        [Tooltip("Arabanın ortasından kaç metre ileriyi görür")]
        [SerializeField] float lookAhead = 9f;

        [Tooltip("Arabanın ortasından sağa / sola kaç metre \"önüm\" sayılır")]
        [SerializeField] float halfWidth = 1.3f;

        [Header("Fren")]
        [Tooltip("Oyuncu önündeyken düşülecek hız (metre/saniye)")]
        [SerializeField] float slowSpeed = 2.5f;

        [Tooltip("Frenin sertliği (metre/saniye²)")]
        [SerializeField] float braking = 30f;

        [Tooltip("Yol açılınca hızlanma (metre/saniye²)")]
        [SerializeField] float acceleration = 8f;

        [Header("Korna")]
        [SerializeField] AudioClip hornSound;

        [Tooltip("SFX grubu: ses ayarları kornaya da işlesin")]
        [SerializeField] AudioMixerGroup output;

        [Range(0f, 1f)][SerializeField] float volume = 0.6f;

        [Tooltip("İki korna arasında en az kaç saniye geçsin")]
        [SerializeField] float hornCooldown = 1.5f;

        CarPathFollower follower;
        Transform player;
        AudioSource speaker;
        float speedLimit;
        float nextHornTime;

        void Start()
        {
            follower = GetComponent<CarPathFollower>();
            speedLimit = follower.Speed;

            GameObject playerObject = GameObject.FindWithTag("Player");
            if (playerObject != null) player = playerObject.transform;

            speaker = gameObject.AddComponent<AudioSource>();
            speaker.playOnAwake = false;
            speaker.spatialBlend = 0f; // 2D: kamera uzakta, 3D ses çok kısık kalırdı
            speaker.outputAudioMixerGroup = output;
            speaker.pitch = Random.Range(0.9f, 1.1f); // her arabanın kornası biraz farklı
        }

        void Update()
        {
            bool blocked = PlayerIsAhead();

            float target = blocked ? slowSpeed : follower.Speed;
            float rate = blocked ? braking : acceleration;
            speedLimit = Mathf.MoveTowards(speedLimit, target, rate * Time.deltaTime);
            follower.SpeedLimit = speedLimit;

            if (blocked && hornSound != null && Time.time >= nextHornTime)
            {
                nextHornTime = Time.time + hornCooldown;
                speaker.PlayOneShot(hornSound, volume);
            }
        }

        bool PlayerIsAhead()
        {
            if (player == null) return false;

            // Oyuncunun yeri arabaya göre: z ileri, x yana
            Vector3 local = transform.InverseTransformPoint(player.position);
            return local.z > 0f && local.z < lookAhead && Mathf.Abs(local.x) < halfWidth;
        }

        // Arabanın "önüm" dediği alanı Scene penceresinde gösterir
        void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.red;
            Gizmos.matrix = transform.localToWorldMatrix;
            Gizmos.DrawWireCube(new Vector3(0f, 0.5f, lookAhead / 2f), new Vector3(halfWidth * 2f, 1f, lookAhead));
        }
    }
}
