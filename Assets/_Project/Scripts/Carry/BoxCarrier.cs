using UnityEngine;
using UnityEngine.InputSystem;
using BenzinIstasyonu;   // PlayerMovement bu namespace'in içinde

// karakterin kutu taşıması. E ile alıyor, G ile bırakıyor. ağır koli karakteri yavaşlatıyor
public class BoxCarrier : MonoBehaviour
{
    [SerializeField] private Transform carryPoint;           // kutunun duracağı yer, kafanın üstü
    [SerializeField] private float putDownDistance = 1.1f;   // kutuyu ne kadar önüme koyayım

    private ProductBox carried;      // elimdeki kutu, null ise elim boş
    private ProductBox nearbyBox;    // yanımda duran kutu, E'ye basınca bu alınıyor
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
        // G: elimde kutu varsa bırak
        if (dropAction.WasPressedThisFrame())
        {
            PutDownBox();
            return;
        }

        // E: elim boşsa ve yanımda kutu varsa al
        // elim doluyken E'ye bir şey yapmıyorum, benzin doldurma vs. E'yi kullanabilsin
        if (pickUpAction == null || !pickUpAction.WasPressedThisFrame()) return;
        if (IsCarrying()) return;
        if (nearbyBox == null) return;
        if (!nearbyBox.CanBePickedUp()) return;

        carried = nearbyBox;
        nearbyBox = null;
        carried.PickUp(carryPoint);
        SetWeight(carried);
        carried.PlayPickUpSound();
        
    }

    public bool IsCarrying()
    {
        return carried != null;
    }

    // bir kutunun alma alanına girince onu aklımda tutuyorum
    void OnTriggerEnter(Collider other)
    {
        ProductBox box = other.GetComponent<ProductBox>();
        if (box != null) nearbyBox = box;
    }

    // alandan çıkınca unutuyorum
    void OnTriggerExit(Collider other)
    {
        ProductBox box = other.GetComponent<ProductBox>();
        if (box != null && box == nearbyBox) nearbyBox = null;
    }

    // ipucu yazıları. elim doluysa sol altta G, boşsa kutunun üstünde E (ağırsa yanında yazıyor)
    void OnGUI()
    {
        if (IsCarrying())
        {
            InteractHint.DrawCorner("[G] Bırak");
        }
        else if (nearbyBox != null && nearbyBox.CanBePickedUp())
        {
            string text = "[E] Al";
            if (nearbyBox.Label() != "") text += " (" + nearbyBox.Label() + ")";
            InteractHint.Draw(nearbyBox.transform.position + Vector3.up * 0.6f, text);
        }
    }

    // G ile bırakma. kutuyu önüme, biraz yukarıdan koyuyorum, kendi düşüp yere oturuyor
    public void PutDownBox()
    {
        if (!IsCarrying()) return;

        // kolinin altı yerden 0.3 m yukarıda olsun, büyük küçük her koli aynı yükseklikten düşsün
        float height = carried.HalfHeight() + 0.3f;
        Vector3 spot = transform.position + transform.forward * putDownDistance + Vector3.up * height;
        Quaternion facing = Quaternion.Euler(0f, transform.eulerAngles.y, 0f);  // kutu benim baktığım yöne dönük dursun

        carried.PutDown(spot, facing);
        carried = null;
        ClearWeight();
    }

    // yağ gibi şeyler de bunu çağırıyor
    public void DropBox()
    {
        if (!IsCarrying()) return;

        carried.Drop();
        carried = null;
        ClearWeight();
    }

    // raf teslim alanı bunu çağırıyor, kutuyu verip elimi boşaltıyor
    public ProductBox HandOver()
    {
        ProductBox box = carried;
        carried = null;
        ClearWeight();
        return box;
    }

    // elimdeki kolinin ağırlığını karaktere yansıtıyorum
    private void SetWeight(ProductBox box)
    {
        if (movement == null) return;
        movement.SpeedMultiplier = box.SpeedMultiplier();
        movement.JumpMultiplier = box.JumpMultiplier();
    }

    // elim boşaldı, normale dön
    private void ClearWeight()
    {
        if (movement == null) return;
        movement.SpeedMultiplier = 1f;
        movement.JumpMultiplier = 1f;
    }
}