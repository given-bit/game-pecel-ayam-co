using System.Collections.Generic;
using UnityEngine;

// dipakai untuk bubble pesanan DAN isi nampan
public class IconRow : MonoBehaviour
{
    [SerializeField] private GameObject iconPrefab;            // GameObject + SpriteRenderer
    [SerializeField] private int columns = 6;                  // nampan: 6, bubble: 1 atau 2
    [SerializeField] private float spacingX = 0.5f;
    [SerializeField] private float spacingY = 0.5f;
    [SerializeField] private float iconSize = 0.4f;            // sisi terpanjang ikon (satuan dunia)
    [SerializeField] private int sortingOrder = 30;            // dipakai kalau Sorting Reference kosong
    [SerializeField] private SpriteRenderer sortingReference;  // opsional: nampan atau BubbleBg
    [SerializeField] private bool debugLog = true;

    readonly List<GameObject> spawned = new List<GameObject>();
    static Sprite placeholder;

    // kotak putih yang diwarnai magenta kalau ikon tidak ditemukan
    static Sprite Placeholder()
    {
        if (placeholder == null)
        {
            var t = Texture2D.whiteTexture;
            placeholder = Sprite.Create(t, new Rect(0, 0, t.width, t.height),
                                        new Vector2(0.5f, 0.5f), t.width);
        }
        return placeholder;
    }

    public void Show(IReadOnlyList<IngredientType> items)
    {
        Clear();
        if (items.Count == 0) return;

        if (iconPrefab == null)
        {
            Debug.LogError($"IconRow '{name}': Icon Prefab belum diisi.", this);
            return;
        }

        var gm = GameManager.Instance;
        int cols = Mathf.Min(Mathf.Max(1, columns), items.Count);
        int rows = Mathf.CeilToInt(items.Count / (float)cols);
        float startX = -(cols - 1) * spacingX / 2f;
        float startY = (rows - 1) * spacingY / 2f;

        for (int i = 0; i < items.Count; i++)
        {
            var go = Instantiate(iconPrefab, transform);
            go.transform.localPosition = new Vector3(startX + (i % cols) * spacingX,
                                                     startY - (i / cols) * spacingY, 0f);
            go.transform.localRotation = Quaternion.identity;

            var sr = go.GetComponent<SpriteRenderer>();
            if (sr == null)
            {
                Debug.LogError($"IconRow '{name}': Icon Prefab tidak punya SpriteRenderer.", this);
                Destroy(go);
                continue;
            }

            Sprite sprite = gm != null ? gm.GetIcon(items[i]) : null;
            if (sprite == null)
            {
                Debug.LogWarning($"IconRow '{name}': ikon {items[i]} tidak ditemukan (nama sprite tidak cocok).", this);
                sprite = Placeholder();
                sr.color = Color.magenta;
            }
            else sr.color = Color.white;

            sr.sprite = sprite;

            // ukuran otomatis: sisi terpanjang gambar = iconSize
            Vector2 size = sprite.bounds.size;
            float fit = iconSize / Mathf.Max(size.x, size.y, 0.0001f);
            go.transform.localScale = Vector3.one * fit;

            // urutan tampil
            if (sortingReference != null)
            {
                sr.sortingLayerID = sortingReference.sortingLayerID;
                sr.sortingOrder = sortingReference.sortingOrder + 1;
            }
            else sr.sortingOrder = sortingOrder;

            if (debugLog)
                Debug.Log($"[IconRow] {name}: {items[i]} -> {sprite.name} ({sprite.rect.width}x{sprite.rect.height}px)", this);

            spawned.Add(go);
        }
    }

    public void Clear()
    {
        foreach (var g in spawned) if (g != null) Destroy(g);
        spawned.Clear();
    }
}