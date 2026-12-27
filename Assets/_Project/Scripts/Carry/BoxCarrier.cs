using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using BenzinIstasyonu;   // PlayerMovement bu namespace'in içinde

// karakterin kutu taşıması. E ile alıyor, G ile bırakıyor. ağır koli karakteri yavaşlatıyor
public class BoxCarrier : MonoBehaviour
{
    [SerializeField] private Transform carryPoint;           // kutunun duracağı yer, kafanın üstü
    [SerializeField] private float putDownDistance = 1.1f;   // kutuyu ne kadar önüme koyayım

    // elimdeki kutular, alttan üste. geliştirme ağacından kapasite alınca birden fazla olabiliyor
    private readonly List<ProductBox> carried = new List<ProductBox>();
    private readonly List<ProductBox> nearby = new List<ProductBox>();   // yanımda duran kutular

    public int Kapasite { get; set; } = 1;
    private PlayerMovement movement; // ağır kolide hızı ve zıplamayı düşürmek için

    private InputAction pickUpAction;
    private InputAction dropAction;

    void Awake()
    {
        movement = GetComponent<PlayerMovement>();

        // E zaten projedeki Interact action'ında var, onu kullanıyorum
        pickUpAction = InputSystem.actions.FindAction("Interact");

        // G'yi ortak input dosyasına eklemedim, herkes o dosyayı değiştiriyor çakışma çıkmasın diye
        // gamepad'de de sol tuş bırakıyor
        dropAction = new InputAction("DropBox", InputActionType.Button);
        dropAction.AddBinding("<Keyboard>/g");
        dropAction.AddBinding("<Gamepad>/buttonWest");
    }

    void OnEnable()
    {
        dropAction.Enable();
    }

    void OnDisable()
    {
        dropAction.Disable();
    }

    void Update()
    {
        if (Time.timeScale == 0f) return; // gün sonu, menü ya da ağaç açık

        // G: elimde kutu varsa bırak
        if (dropAction.WasPressedThisFrame())
        {
            PutDownBox();
            return;
        }

        // E: elimde yer varsa ve yanımda kutu varsa al
        // elim doluyken E'ye bir şey yapmıyorum, benzin doldurma vs. E'yi kullanabilsin
        if (pickUpAction == null || !pickUpAction.WasPressedThisFrame()) return;
        ProductBox box = NearbyBox();
        if (box == null) return;

        // yeni kutu en üste gelsin
        float height = 0f;
        foreach (ProductBox b in carried) height += b.HalfHeight() * 2f;
        if (carried.Count > 0) height += box.HalfHeight() - carried[0].HalfHeight();

        nearby.Remove(box);
        carried.Add(box);
        box.PickUp(carryPoint);
        box.transform.position += Vector3.up * height;
        UpdateWeight();
        box.PlayPickUpSound();
    }

    public bool IsCarrying()
    {
        return carried.Count > 0;
    }

    // alınabilecek kutu: elim doluysa ya da yanımda yoksa null
    private ProductBox NearbyBox()
    {
        nearby.RemoveAll(b => b == null);
        if (carried.Count >= Kapasite) return null;
        return nearby.Find(b => b.CanBePickedUp() && !WallBetween(b));
    }

    // alma alanı duvarın arkasına da taşıyor, arada duvar varsa kutu alınmasın
    private bool WallBetween(ProductBox box)
    {
        Vector3 from = transform.position + Vector3.up * 0.8f;
        Vector3 way = box.transform.position - from;
        foreach (RaycastHit hit in Physics.RaycastAll(from, way, way.magnitude, ~0, QueryTriggerInteraction.Ignore))
        {
            if (hit.transform.IsChildOf(transform)) continue;
            if (hit.collider.GetComponentInParent<ProductBox>() == null) return true;
        }
        return false;
    }

    // bir kutunun alma alanına girince onu aklımda tutuyorum
    void OnTriggerEnter(Collider other)
    {
        ProductBox box = other.GetComponent<ProductBox>();
        if (box != null && !nearby.Contains(box)) nearby.Add(box);
    }

    // alandan çıkınca unutuyorum
    void OnTriggerExit(Collider other)
    {
        ProductBox box = other.GetComponent<ProductBox>();
        if (box != null) nearby.Remove(box);
    }

    // ipucu yazıları. elim doluysa sol altta G, boşsa kutunun üstünde E (ağırsa yanında yazıyor)
    void OnGUI()
    {
        if (IsCarrying())
        {
            InteractHint.DrawCorner(Kapasite > 1 ? "[G] Bırak (" + carried.Count + "/" + Kapasite + ")" : "[G] Bırak");
        }

        ProductBox box = NearbyBox();
        if (box != null)
        {
            string text = "[E] Al";
            if (box.Label() != "") text += " (" + box.Label() + ")";
            InteractHint.Draw(box.transform.position + Vector3.up * 0.6f, text);
        }
    }

    // G ile bırakma. kutuyu önüme, biraz yukarıdan koyuyorum, kendi düşüp yere oturuyor
    public void PutDownBox()
    {
        if (!IsCarrying()) return;

        // kolinin altı yerden 0.3 m yukarıda olsun, büyük küçük her koli aynı yükseklikten düşsün
        ProductBox box = HandOver();   // en üstteki
        float height = box.HalfHeight() + 0.3f;
        Vector3 spot = transform.position + transform.forward * putDownDistance + Vector3.up * height;
        Quaternion facing = Quaternion.Euler(0f, transform.eulerAngles.y, 0f);  // kutu benim baktığım yöne dönük dursun

        box.PutDown(spot, facing);
    }

    // yağ gibi şeyler de bunu çağırıyor
    public void DropBox()
    {
        if (!IsCarrying()) return;

        while (IsCarrying()) HandOver().Drop();
    }

    // en üstteki kutuyu verir. raf teslim alanı elim boşalana kadar çağırıyor
    public ProductBox HandOver()
    {
        ProductBox box = carried[carried.Count - 1];
        carried.RemoveAt(carried.Count - 1);
        UpdateWeight();
        return box;
    }

    // elimdeki en ağır kolinin etkisini karaktere yansıtıyorum. elim boşsa normale dönüyor
    private void UpdateWeight()
    {
        if (movement == null) return;
        float speed = 1f, jump = 1f;
        foreach (ProductBox b in carried)
        {
            speed = Mathf.Min(speed, b.SpeedMultiplier());
            jump = Mathf.Min(jump, b.JumpMultiplier());
        }
        movement.SpeedMultiplier = speed;
        movement.JumpMultiplier = jump;
    }
}