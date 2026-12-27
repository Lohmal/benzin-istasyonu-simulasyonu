using UnityEngine;
using UnityEngine.Rendering;

public class CameraZone : MonoBehaviour
{
    [SerializeField] private GameObject zoneCamera;

    [Tooltip("Oyuncu bu alandayken gizlenen tabela, tente gibi ön cephe parçaları")]
    [SerializeField] private Renderer[] hideWhileInside;

    void Start()
    {
        // Inspector'dan atanmadıysa sahnedeki CM_ZoneCamera'yı otomatik bulur
        if (zoneCamera == null)
        {
            GameObject foundCam = GameObject.Find("CM_ZoneCamera");
            if (foundCam != null)
            {
                zoneCamera = foundCam;
            }
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        if (zoneCamera != null)
        {
            zoneCamera.SetActive(true);
        }
        HideFront(true);
    }

    void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        if (zoneCamera != null)
        {
            zoneCamera.SetActive(false);
        }
        HideFront(false);
    }

    // gölgesi kalsın, içerinin ışığı birden değişmesin
    void HideFront(bool hide)
    {
        foreach (Renderer r in hideWhileInside)
            r.shadowCastingMode = hide ? ShadowCastingMode.ShadowsOnly : ShadowCastingMode.On;
    }
}