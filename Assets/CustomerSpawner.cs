using System.Collections;
using UnityEngine;

public class CustomerSpawner : MonoBehaviour
{
    public Customer customerPrefab;
    public Transform spawnPoint, exitPoint, customerLayer;
    public Transform[] slots;               // Slot1, Slot2
    public float backLaneOffset = 0.4f;
    public float slotStagger = 1.5f;        // jeda muncul antar slot di awal

    void Start()
    {
        for (int i = 0; i < slots.Length; i++)
            StartCoroutine(SlotRoutine(slots[i], i * slotStagger));
    }

    IEnumerator SlotRoutine(Transform slot, float firstDelay)
    {
        yield return new WaitForSeconds(firstDelay);
        var gm = GameManager.Instance;

        while (gm.IsPlaying)
        {
            bool done = false;
            Customer c = Spawn(slot);
            c.OnFinished += (result, reward) => { gm.RegisterResult(result, reward); done = true; };

            yield return new WaitUntil(() => done || !gm.IsPlaying);
            yield return new WaitForSeconds(Random.Range(gm.Config.respawnMin, gm.Config.respawnMax));
        }
    }

    Customer Spawn(Transform slot)
    {
        var cfg = GameManager.Instance.Config;
        float backY = slot.position.y + backLaneOffset;
        var start = new Vector3(spawnPoint.position.x, backY, slot.position.z);

        var c = Instantiate(customerPrefab, start, Quaternion.identity, customerLayer);
        c.Init(OrderFactory.Create(cfg), cfg, slot.position, backY, exitPoint.position.x);
        return c;
    }
}