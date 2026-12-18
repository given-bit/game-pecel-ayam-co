using System.Linq;
using UnityEngine;

public abstract class Draggable : MonoBehaviour
{
    [SerializeField] private int dragBoost = 100;     // saat di-drag tampil paling depan

    protected Vector3 homePos;
    Camera cam;
    Vector3 grabOffset;
    bool dragging;
    SpriteRenderer[] renderers;
    int[] originalOrders;

    protected virtual void Awake()
    {
        cam = Camera.main;
        homePos = transform.position;
    }

    protected virtual bool CanDrag() =>
        GameManager.Instance != null && GameManager.Instance.IsPlaying;

    protected virtual void Accepted() => SnapBack();                      // wajib diisi tiap turunan
    protected virtual void Rejected() => SnapBack();
    protected void SnapBack() => transform.position = homePos;

    Vector3 MouseWorld()
    {
        if (cam == null) cam = Camera.main;           // pengaman kalau Awake belum sempat jalan
        var p = cam.ScreenToWorldPoint(Input.mousePosition);
        p.z = 0;
        return p;
    }

    void OnMouseDown() => BeginDrag();


    public void SetHome(Vector3 position) => homePos = position;

    // dipanggil juga oleh FoodSource setelah memunculkan makanan
    public void BeginDrag()
    {
        if (dragging || !CanDrag()) return;
        dragging = true;

        grabOffset = transform.position - MouseWorld();
        grabOffset.z = 0;

        renderers = GetComponentsInChildren<SpriteRenderer>();
        originalOrders = renderers.Select(r => r.sortingOrder).ToArray();
        foreach (var r in renderers) r.sortingOrder += dragBoost;
    }

    void Update()
    {
        if (!dragging) return;

        var p = MouseWorld() + grabOffset;
        transform.position = new Vector3(p.x, p.y, homePos.z);

        if (Input.GetMouseButtonUp(0)) Drop();
    }

    // orientasi dikunci: tidak pernah miring atau berputar
    void LateUpdate() => transform.rotation = Quaternion.identity;

    void Drop()
    {
        dragging = false;
        var target = FindTarget();
        RestoreOrder();

        if (target != null)
        {
            target.Accept(this);
            Accepted();
        }
        else
        {
            Rejected();
        }
    }

    IDropTarget FindTarget()
    {
        Vector3 worldPos = MouseWorld();
        var hits = Physics2D.OverlapPointAll(worldPos);
        Debug.Log($"[Draggable] Drop '{name}' di {worldPos}, kena {hits.Length} collider");

        foreach (var hit in hits)
        {
            if (hit.transform.IsChildOf(transform)) continue;

            foreach (var t in hit.GetComponentsInParent<IDropTarget>())
            {
                bool canAccept = t.CanAccept(this);
                Debug.Log($"[Draggable] Cek target: {t.GetType().Name} (objek: {hit.name}), CanAccept = {canAccept}");
                if (canAccept) return t;
            }
        }
        return null;
    }

    void RestoreOrder()
    {
        if (renderers == null) return;
        for (int i = 0; i < renderers.Length; i++)
            if (renderers[i] != null) renderers[i].sortingOrder = originalOrders[i];
    }
}