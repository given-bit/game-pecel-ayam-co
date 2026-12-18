using UnityEngine;

public enum PanState { Empty, Frying, Done, Burnt }

public class FryingPan : MonoBehaviour, IDropTarget
{
    [Header("Waktu masak (detik)")]
    [SerializeField] private float cookTime = 7f;     // matang
    [SerializeField] private float burnTime = 10f;    // lewat ini gosong

    [Header("Ayam di wajan")]
    [SerializeField] private SpriteRenderer chickenVisual;   // SpriteRenderer milik AyamWajan
    [SerializeField] private PanChicken chickenDrag;         // komponen PanChicken di AyamWajan
    [SerializeField] private Transform chickenAnchor;        // titik di tengah wajan
    [SerializeField] private SpriteRenderer wokRenderer;     // opsional: supaya ayam selalu tampil di atas wajan
    [SerializeField] private Sprite rawSprite, doneSprite, burntSprite;

    public PanState State { get; private set; } = PanState.Empty;
    float timer;

    public IngredientType ResultIngredient =>
        State == PanState.Burnt ? IngredientType.AyamGosong : IngredientType.AyamMatang;

    void Start() => chickenVisual.gameObject.SetActive(false);

    // hanya ayam mentah, dan hanya kalau wajan kosong
    public bool CanAccept(Draggable item) =>
        State == PanState.Empty && item is IIngredient i && i.Ingredient == IngredientType.AyamMentah;

    public void Accept(Draggable item)
    {
        State = PanState.Frying;
        timer = 0f;
        ShowChicken(rawSprite);
    }

    void Update()
    {
        if (State == PanState.Empty || State == PanState.Burnt) return;

        var gm = GameManager.Instance;
        if (gm == null || !gm.IsPlaying) return;

        timer += Time.deltaTime;

        if (timer >= burnTime)
        {
            State = PanState.Burnt;
            chickenVisual.sprite = burntSprite;
        }
        else if (timer >= cookTime && State == PanState.Frying)
        {
            State = PanState.Done;
            chickenVisual.sprite = doneSprite;
        }
    }

    void ShowChicken(Sprite sprite)
    {
        if (sprite == null)
            Debug.LogWarning("FryingPan: Raw/Done/Burnt Sprite belum diisi di Inspector.", this);

        var t = chickenVisual.transform;

        // pindahkan ke titik anchor, tapi z tetap (supaya klik mengenai ayam, bukan wajan)
        Vector3 p = chickenAnchor != null ? chickenAnchor.position : t.position;
        p.z = t.position.z;
        t.position = p;
        if (chickenDrag != null) chickenDrag.SetHome(p);     // titik kembali ikut anchor

        if (wokRenderer != null)
            chickenVisual.sortingOrder = wokRenderer.sortingOrder + 1;

        chickenVisual.sprite = sprite;
        chickenVisual.color = Color.white;
        chickenVisual.gameObject.SetActive(true);
    }

    public void Clear()
    {
        State = PanState.Empty;
        chickenVisual.gameObject.SetActive(false);
    }
}