using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[Serializable]
public class IngredientIcon { public IngredientType type; public Sprite sprite; }

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }
    public static int CurrentDay = 1;     // static: bertahan saat scene di-reload
    public static int TotalMoney = 0;

    public DayConfig[] days;              // isi 5 asset, urut hari 1..5
    public IngredientIcon[] icons;        // sprite tiap bahan (untuk bubble & nampan)
    public int startHour = 8, endHour = 17;

    public DayConfig Config { get; private set; }
    public bool IsPlaying { get; private set; }
    public int MoneyToday { get; private set; }
    public int Satisfied { get; private set; }
    public int Timeouts { get; private set; }
    public int Wrongs { get; private set; }
    public bool IsLastDay => CurrentDay >= days.Length;
    public event Action OnDayEnded;

    float elapsed;
    Dictionary<IngredientType, Sprite> iconMap;

    void Awake()
    {
        Instance = this;
        Time.timeScale = 1f;
        Config = days[Mathf.Clamp(CurrentDay - 1, 0, days.Length - 1)];
        iconMap = icons.ToDictionary(i => i.type, i => i.sprite);
        IsPlaying = true;
    }

    void Update()
    {
        if (!IsPlaying) return;
        elapsed += Time.deltaTime;
        if (elapsed >= Config.dayDuration) EndDay();
    }

    public string ClockText
    {
        get
        {
            float p = Mathf.Clamp01(elapsed / Config.dayDuration);   // jam maju, bukan mundur
            int total = Mathf.RoundToInt(Mathf.Lerp(startHour * 60, endHour * 60, p));
            return $"{total / 60:00}:{total % 60:00}";
        }
    }

    public Sprite GetIcon(IngredientType t) => iconMap.TryGetValue(t, out var s) ? s : null;

    public void RegisterResult(OrderResult result, int money)
    {
        if (!IsPlaying) return;
        switch (result)
        {
            case OrderResult.Satisfied:  Satisfied++; MoneyToday += money; break;
            case OrderResult.Timeout:    Timeouts++;  break;
            case OrderResult.WrongOrder: Wrongs++;    break;
        }
    }

    void EndDay()
    {
        IsPlaying = false;
        TotalMoney += MoneyToday;
        Time.timeScale = 0f;              // bekukan scene, panel ringkasan muncul
        OnDayEnded?.Invoke();
    }
}