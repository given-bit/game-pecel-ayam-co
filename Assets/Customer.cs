using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Customer : MonoBehaviour, IDropTarget
{
    [Header("Gerak")]
    public float speed = 2.5f;
    public float bounceHeight = 0.08f;
    public float bounceSpeed = 14f;
    public Transform visual;
    public SpriteRenderer sprite;
    public int frontOrder = 5, backOrder = 4;

    [Header("UI di atas kepala")]
    public GameObject bubble;
    public IconRow orderRow;
    public Transform patienceBar;
    public SpriteRenderer patienceFill;

    [Header("Reaksi")]
    public SpriteRenderer reaction;      // hijau = puas, merah = waktu habis, kuning = salah

    public CustomerState State { get; private set; } = CustomerState.Entering;
    public event Action<OrderResult, int> OnFinished;

    Order order;
    DayConfig cfg;
    float patience, maxPatience, backY, exitX, bounceOffset;
    readonly Queue<Vector3> path = new Queue<Vector3>();

    void Awake()
    {
        bounceOffset = UnityEngine.Random.value * 10f;
        bubble.SetActive(false);
        patienceBar.gameObject.SetActive(false);
        reaction.gameObject.SetActive(false);
    }

    public void Init(Order o, DayConfig c, CustomerProfile profile, Vector3 slotPos, float laneY, float exitPosX)
    {
        order = o; cfg = c;
        maxPatience = patience = c.patience;
        backY = laneY; exitX = exitPosX;

        if (profile != null && sprite != null)
            sprite.sprite = profile.sprite; // ganti ke nama field gambarmu di CustomerProfile jika berbeda

        SetLane(true);                                          // masuk lewat jalur belakang
        path.Enqueue(new Vector3(slotPos.x, backY, slotPos.z)); // jalan di belakang sampai di atas slot
        path.Enqueue(slotPos);                                  // lalu turun ke slot
    }

    void SetLane(bool back)
    {
        sprite.sortingOrder = back ? backOrder : frontOrder;
        sprite.color = back ? new Color(0.8f, 0.8f, 0.8f) : Color.white;
        transform.localScale = Vector3.one * (back ? 0.9f : 1f);
    }

    void Update()
    {
        Move();
        if (State != CustomerState.Waiting) return;

        patience -= Time.deltaTime;
        float r = Mathf.Clamp01(patience / maxPatience);
        patienceBar.localScale = new Vector3(r, 1f, 1f);
        patienceFill.color = Color.Lerp(Color.red, Color.green, r);

        if (patience <= 0f) Finish(OrderResult.Timeout, 0);
    }

    void Move()
    {
        if (path.Count == 0) { visual.localPosition = Vector3.zero; return; }

        Vector3 target = path.Peek();
        transform.position = Vector3.MoveTowards(transform.position, target, speed * Time.deltaTime);

        // tuing-tuing kecil
        float y = Mathf.Abs(Mathf.Sin(Time.time * bounceSpeed + bounceOffset)) * bounceHeight;
        visual.localPosition = new Vector3(0, y, 0);

        if ((transform.position - target).sqrMagnitude > 0.0001f) return;

        path.Dequeue();
        if (State == CustomerState.Entering && path.Count == 1) SetLane(false);   // mulai turun ke depan
        if (path.Count > 0) return;

        if (State == CustomerState.Entering) StartWaiting();
        else if (State == CustomerState.Leaving) Destroy(gameObject);
    }

    void StartWaiting()
    {
        State = CustomerState.Waiting;
        bubble.SetActive(true);
        orderRow.Show(order.Items);
        patienceBar.gameObject.SetActive(true);
    }

    // ---- menerima nampan ----
    public bool CanAccept(Draggable item) =>
        State == CustomerState.Waiting && item is Tray t && t.Contents.Count > 0;

    public void Accept(Draggable item)
    {
        var tray = (Tray)item;
        if (order.Matches(tray.Contents)) Finish(OrderResult.Satisfied, CalcReward());
        else                              Finish(OrderResult.WrongOrder, 0);
    }

    int CalcReward()
    {
        float r = Mathf.Clamp01(patience / maxPatience);
        return order.Items.Count * cfg.pricePerItem + Mathf.RoundToInt(cfg.tipMax * r);
    }

    void Finish(OrderResult result, int reward)
    {
        State = CustomerState.Leaving;      // kunci supaya tidak diproses dua kali
        bubble.SetActive(false);
        patienceBar.gameObject.SetActive(false);
        orderRow.Clear();
        OnFinished?.Invoke(result, reward);
        StartCoroutine(ReactThenLeave(result));
    }

    IEnumerator ReactThenLeave(OrderResult result)
    {
        reaction.color = result == OrderResult.Satisfied ? Color.green
                       : result == OrderResult.Timeout   ? Color.red : Color.yellow;
        reaction.gameObject.SetActive(true);
        yield return new WaitForSeconds(1.2f);
        reaction.gameObject.SetActive(false);

        // naik ke jalur belakang lalu jalan ke kanan, lewat di belakang pelanggan lain
        SetLane(true);
        var p = transform.position;
        path.Clear();
        path.Enqueue(new Vector3(p.x, backY, p.z));
        path.Enqueue(new Vector3(exitX, backY, p.z));
    }
}