using System.Collections.Generic;
using UnityEngine;

public class OtomatikKapi : MonoBehaviour
{
    [Header("Kapılar")]
    [SerializeField] Transform solKapi;
    [SerializeField] Transform sagKapi;

    [Header("Ayarlar")]
    [SerializeField] float acilmaMesafesi = 1f;   // Her kapının kayacağı mesafe
    [SerializeField] float hiz = 2f;              // Saniyedeki hareket hızı
    [SerializeField] string oyuncuTag = "Player";

    Vector3 solKapali, sagKapali, solAcik, sagAcik;
    readonly HashSet<Collider> icerdekiler = new HashSet<Collider>();

    void Start()
    {
        solKapali = solKapi.localPosition;
        sagKapali = sagKapi.localPosition;

        // Sol kapı sola (-X), sağ kapı sağa (+X) kayar
        solAcik = solKapali + Vector3.left * acilmaMesafesi;
        sagAcik = sagKapali + Vector3.right * acilmaMesafesi;
    }

    void Update()
    {
        // kapının önünde kaybolan (giden müşteri, yakalanan hırsız) kapıyı açık bırakmasın
        icerdekiler.RemoveWhere(c => c == null || !c.enabled || !c.gameObject.activeInHierarchy);
        bool acik = icerdekiler.Count > 0;

        Vector3 solHedef = acik ? solAcik : solKapali;
        Vector3 sagHedef = acik ? sagAcik : sagKapali;

        float adim = hiz * Time.deltaTime;
        solKapi.localPosition = Vector3.MoveTowards(solKapi.localPosition, solHedef, adim);
        sagKapi.localPosition = Vector3.MoveTowards(sagKapi.localPosition, sagHedef, adim);
    }

    // Player ya da market müşterisi mi?
    bool GecerliMi(Collider other)
    {
        return other.CompareTag(oyuncuTag)
            || other.GetComponentInParent<Market.MarketCustomerHareket>() != null
            || other.GetComponentInParent<BenzinIstasyonu.DepoWorker>() != null // depo görevlisi koli taşırken
            || other.GetComponentInParent<Thief>() != null
            || other.GetComponentInParent<Guard>() != null;
    }

    void OnTriggerEnter(Collider other)
    {
        if (GecerliMi(other))
            icerdekiler.Add(other);
    }

    void OnTriggerExit(Collider other)
    {
        icerdekiler.Remove(other);
    }
}