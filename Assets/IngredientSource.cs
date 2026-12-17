using UnityEngine;

public class IngredientSource : MonoBehaviour
{
    [SerializeField] private IngredientType type;
    [SerializeField] private FoodItem itemPrefab;
    [SerializeField] private Sprite itemSprite;     // gambar makanan yang keluar; kosong = pakai ikon
    [SerializeField] private int unlockDay = 1;

    void Awake()
    {
        if (GameManager.CurrentDay < unlockDay) gameObject.SetActive(false);
    }

    void OnMouseDown()
    {
        var gm = GameManager.Instance;
        if (gm == null || !gm.IsPlaying) return;

        Vector3 m = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        var item = Instantiate(itemPrefab, new Vector3(m.x, m.y, -1f), Quaternion.identity);

        item.Init(type, itemSprite != null ? itemSprite : gm.GetIcon(type));
        item.BeginDrag();                           // langsung ikut mouse, tanpa klik ulang
    }
}