using System.Collections.Generic;
using UnityEngine;

// dipakai untuk bubble pesanan pelanggan DAN isi nampan
public class IconRow : MonoBehaviour
{
    public GameObject iconPrefab;      // GameObject + SpriteRenderer
    public float spacing = 0.5f;
    public float iconScale = 0.4f;
    public int sortingOrder = 30;

    readonly List<GameObject> spawned = new List<GameObject>();

    public void Show(IReadOnlyList<IngredientType> items)
    {
        Clear();
        float startX = -(items.Count - 1) * spacing / 2f;
        for (int i = 0; i < items.Count; i++)
        {
            var go = Instantiate(iconPrefab, transform);
            go.transform.localPosition = new Vector3(startX + i * spacing, 0, 0);
            go.transform.localScale = Vector3.one * iconScale;
            var sr = go.GetComponent<SpriteRenderer>();
            sr.sprite = GameManager.Instance.GetIcon(items[i]);
            sr.sortingOrder = sortingOrder;
            spawned.Add(go);
        }
    }

    public void Clear()
    {
        foreach (var g in spawned) Destroy(g);
        spawned.Clear();
    }
}