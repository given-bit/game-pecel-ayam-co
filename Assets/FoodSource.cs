using System.Collections;
using UnityEngine;

public class FoodSource : MonoBehaviour
{
    [SerializeField] private IngredientType type;
    [SerializeField] private FoodItem itemPrefab;
    [SerializeField] private Sprite itemSprite;          // gambar makanan yang keluar saat diklik
    [SerializeField] private float itemScale = 1f;       // atur ukuran salinan kalau terlalu besar/kecil
    [SerializeField] private int unlockDay = 1;
    [SerializeField] private GameObject newBadge;        // opsional
    [SerializeField] private GameObject emptySlot;       // opsional, tampil sebelum bahan terbuka

    Vector3 baseScale;
    bool popping;
    Camera cam;

    void Awake()
    {
        cam = Camera.main;
        baseScale = transform.localScale;

        if (GameManager.CurrentDay < unlockDay)
        {
            if (emptySlot != null) emptySlot.SetActive(true);
            gameObject.SetActive(false);                 // belum terbuka -> tidak terlihat
            return;
        }

        if (emptySlot != null) emptySlot.SetActive(false);
        if (newBadge != null) newBadge.SetActive(false);
    }

    void Start()
    {
        // efek hanya di hari pertama bahan ini terbuka
        if (unlockDay > 1 && GameManager.CurrentDay == unlockDay)
        {
            if (newBadge != null) newBadge.SetActive(true);
            StartCoroutine(PopIn());
        }
    }

    IEnumerator PopIn()
    {
        popping = true;
        transform.localScale = Vector3.zero;

        const float duration = 0.4f;
        for (float t = 0f; t < duration; t += Time.unscaledDeltaTime)
        {
            float k = t / duration;
            float bounce = 1f + 0.15f * Mathf.Sin(k * Mathf.PI);
            transform.localScale = baseScale * Mathf.Sin(k * Mathf.PI * 0.5f) * bounce;
            yield return null;
        }
        transform.localScale = baseScale;
        popping = false;
    }

    void OnMouseEnter() { if (!popping) transform.localScale = baseScale * 1.05f; }
    void OnMouseExit()  { if (!popping) transform.localScale = baseScale; }

    void OnMouseDown()
    {
        var gm = GameManager.Instance;
        if (gm == null || !gm.IsPlaying) return;

        if (itemPrefab == null)
        {
            Debug.LogError($"FoodSource '{name}': Item Prefab belum diisi.", this);
            return;
        }

        Sprite sprite = itemSprite != null ? itemSprite : gm.GetIcon(type);
        if (sprite == null)
        {
            Debug.LogWarning($"FoodSource '{name}': Item Sprite kosong dan ikon {type} tidak ditemukan.", this);
            return;
        }

        if (newBadge != null) newBadge.SetActive(false);

        if (cam == null) cam = Camera.main;
        Vector3 m = cam.ScreenToWorldPoint(Input.mousePosition);

        var item = Instantiate(itemPrefab, new Vector3(m.x, m.y, -1f), Quaternion.identity);
        item.transform.localScale *= itemScale;
        item.Init(type, sprite);
        item.BeginDrag();
    }
}