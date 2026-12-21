using UnityEngine;

namespace BenzinIstasyonu
{
    public class PlayerFallDetector : MonoBehaviour
    {
        [SerializeField] float dusmeYuksekligi = -10f;
        [SerializeField] DayTimer dayTimer;
        bool dustu;

        void Update()
        {
            if (dustu || transform.position.y >= dusmeYuksekligi) return;
            if (dayTimer == null)
            {
                Debug.LogError("Düşme kontrolü için DayTimer referansı atanmalı.", this);
                enabled = false;
                return;
            }
            dustu = true;
            dayTimer.DuserekGunuBitir();
        }
    }
}
