using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class CustomerPicker
{
    readonly List<CustomerProfile> pool;
    readonly Queue<CustomerProfile> intro;                  // karakter yang baru terbuka hari ini
    readonly Queue<CustomerProfile> bag = new Queue<CustomerProfile>();
    CustomerProfile last;

    public CustomerPicker(IEnumerable<CustomerProfile> all, int day)
    {
        pool = all.Where(p => p != null && p.UnlockDay <= day).ToList();
        if (pool.Count == 0)
            throw new GameConfigException($"Tidak ada CustomerProfile yang terbuka di hari {day}.");

        // hanya karakter yang baru terbuka di hari > 1 yang dimunculkan lebih dulu
        intro = new Queue<CustomerProfile>(pool.Where(p => day > 1 && p.UnlockDay == day));
    }

    public CustomerProfile Next()
    {
        last = intro.Count > 0 ? intro.Dequeue() : FromBag();
        return last;
    }

    CustomerProfile FromBag()
    {
        if (bag.Count == 0) Refill();
        return bag.Dequeue();
    }

    void Refill()
    {
        var shuffled = pool.OrderBy(_ => Random.value).ToList();

        // jangan sama dengan pelanggan terakhir
        if (shuffled.Count > 1 && shuffled[0] == last)
        {
            int end = shuffled.Count - 1;
            (shuffled[0], shuffled[end]) = (shuffled[end], shuffled[0]);
        }
        foreach (var p in shuffled) bag.Enqueue(p);
    }
}