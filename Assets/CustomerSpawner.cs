using System.Collections;
using UnityEngine;

public class CustomerSpawner : MonoBehaviour
{
    [SerializeField] private Customer customerPrefab;
    [SerializeField] private Transform spawnPoint, exitPoint, customerLayer;
    [SerializeField] private Transform[] slots;              // Slot1 (kiri), Slot2 (tengah)
    [SerializeField] private CustomerProfile[] profiles;     // 12 karakter
    [SerializeField] private float backLaneOffset = 0.4f;
    [SerializeField] private float lineSpacing = 1.2f;       // jarak antar pelanggan saat jalan masuk
    [SerializeField] private float firstDelay = 1f;

    CustomerPicker picker;
    int spawned;

    void Start()
    {
        try { picker = new CustomerPicker(profiles, GameManager.CurrentDay); }
        catch (GameConfigException e)
        {
            Debug.LogError("Spawner: " + e.Message);
            enabled = false;
            return;
        }
        StartCoroutine(WaveRoutine());
    }

    IEnumerator WaveRoutine()
    {
        var gm = GameManager.Instance;
        if (gm == null || !gm.IsPlaying) yield break;

        yield return new WaitForSeconds(firstDelay);

        while (gm.IsPlaying && spawned < gm.CustomersTarget)
        {
            int count = Mathf.Min(slots.Length, gm.CustomersTarget - spawned);
            int finished = 0;

            for (int i = 0; i < count; i++)
            {
                var c = Spawn(i, count);
                spawned++;
                c.OnFinished += (result, reward) =>
                {
                    gm.RegisterResult(result, reward);
                    finished++;
                };
            }

            yield return new WaitUntil(() => finished >= count || !gm.IsPlaying);
            yield return new WaitForSeconds(Random.Range(gm.Config.respawnMin, gm.Config.respawnMax));
        }
    }

    Customer Spawn(int slotIndex, int count)
    {
        var cfg = GameManager.Instance.Config;
        Transform slot = slots[slotIndex];

        float backY = slot.position.y + backLaneOffset;
        // yang tujuannya paling jauh berangkat paling depan, jadi berjajar rapi saat masuk
        float startX = spawnPoint.position.x - (count - 1 - slotIndex) * lineSpacing;
        var start = new Vector3(startX, backY, slot.position.z);

        var c = Instantiate(customerPrefab, start, Quaternion.identity, customerLayer);
        c.Init(OrderFactory.Create(cfg), cfg, picker.Next(), slot.position, backY, exitPoint.position.x);
        return c;
    }
}