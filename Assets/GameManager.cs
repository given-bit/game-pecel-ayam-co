using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using UnityEngine;

// Exception khusus untuk kesalahan konfigurasi game
public class GameConfigException : Exception
{
    public GameConfigException(string message) : base(message) { }
}

public class GameManager : MonoBehaviour
{
    // ---------- Singleton & data yang bertahan antar scene ----------
    public static GameManager Instance { get; private set; }
    public static int CurrentDay = 1;
    public static int TotalMoney = 0;

    public static void NewGame()
    {
        CurrentDay = 1;
        TotalMoney = 0;
    }

    // ---------- Diisi lewat Inspector ----------
    [Header("Konfigurasi")]
    [SerializeField] private DayConfig[] days;       // Day1..Day5, urut
    [SerializeField] private int startHour = 8;
    [SerializeField] private int endHour = 17;

    // ---------- State (hanya bisa dibaca dari luar) ----------
    public DayConfig Config { get; private set; }
    public bool IsPlaying { get; private set; }
    public int MoneyToday { get; private set; }
    public int Satisfied { get; private set; }
    public int Timeouts { get; private set; }
    public int Wrongs { get; private set; }
    public int CustomersTarget { get; private set; }
    public int Finished { get; private set; }
    public bool IsLastDay => days != null && CurrentDay >= days.Length;

    public event Action OnDayEnded;

    // ---------- Internal ----------
    const string IconFolder = "Icons";               // Assets/Resources/Icons
    const float EndDelay = 1.5f;                     // jeda supaya pelanggan terakhir sempat bereaksi
    float elapsed;
    bool endScheduled;
    Dictionary<IngredientType, Sprite> iconMap = new Dictionary<IngredientType, Sprite>();

    void Awake()
    {
        Instance = this;
        Time.timeScale = 1f;

        try
        {
            if (days == null || days.Length == 0)
                throw new GameConfigException("Array 'days' di GameManager belum diisi.");

            Config = days[Mathf.Clamp(CurrentDay - 1, 0, days.Length - 1)];
            if (Config == null)
                throw new GameConfigException("Ada elemen kosong di array 'days'.");

            LoadIcons();

            // Undi jumlah pelanggan hari ini (misal 5..7)
            CustomersTarget = UnityEngine.Random.Range(Config.customersMin, Config.customersMax + 1);
            Finished = 0;
            endScheduled = false;
            IsPlaying = true;
        }
        catch (GameConfigException e)
        {
            Debug.LogError("Konfigurasi game salah: " + e.Message);
            enabled = false;                          // hentikan Update, game tidak berjalan
        }
    }

    void Update()
    {
        if (!IsPlaying) return;

        elapsed += Time.deltaTime;
        if (elapsed >= Config.dayDuration) EndDay();
    }

    // ---------- Jam: maju dari pagi ke sore ----------
    public string ClockText
    {
        get
        {
            if (Config == null) return "--:--";

            float p = Mathf.Clamp01(elapsed / Config.dayDuration);
            int total = Mathf.RoundToInt(Mathf.Lerp(startHour * 60, endHour * 60, p));
            return $"{total / 60:00}:{total % 60:00}";
        }
    }

    // ---------- Ikon bahan: dicocokkan dari nama sprite ----------
    void LoadIcons()
    {
        iconMap.Clear();

        foreach (var s in Resources.LoadAll<Sprite>(IconFolder))
        {
            // buang akhiran _angka, misalnya "Nasi_0" -> "Nasi"
            string clean = Regex.Replace(s.name, @"_\d+$", "");

            if (Enum.TryParse(clean, true, out IngredientType type) &&
                Enum.IsDefined(typeof(IngredientType), type))
                iconMap[type] = s;
            else
                Debug.LogWarning($"Sprite '{s.name}' di Resources/{IconFolder} tidak cocok dengan nama IngredientType.");
        }

        foreach (IngredientType t in Enum.GetValues(typeof(IngredientType)))
            if (t != IngredientType.AyamMentah && !iconMap.ContainsKey(t))
                Debug.LogWarning($"Ikon untuk {t} belum ada. Buat file {t}.png di Resources/{IconFolder}.");
    }

    public Sprite GetIcon(IngredientType t) =>
        iconMap.TryGetValue(t, out var s) ? s : null;

    // ---------- Hasil pelanggan ----------
    public void RegisterResult(OrderResult result, int money)
    {
        if (!IsPlaying) return;

        switch (result)
        {
            case OrderResult.Satisfied:
                Satisfied++;
                MoneyToday += money;
                break;
            case OrderResult.Timeout:
                Timeouts++;
                break;
            case OrderResult.WrongOrder:
                Wrongs++;
                break;
        }

        Finished++;
        if (Finished >= CustomersTarget && !endScheduled)
        {
            endScheduled = true;
            Invoke(nameof(EndDay), EndDelay);
        }
    }

    // ---------- Akhir hari ----------
    void EndDay()
    {
        if (!IsPlaying) return;                       // cegah terpanggil dua kali
        CancelInvoke(nameof(EndDay));                 // batalkan jadwal lain kalau waktu habis lebih dulu

        IsPlaying = false;
        TotalMoney += MoneyToday;
        Time.timeScale = 0f;                          // bekukan scene
        OnDayEnded?.Invoke();                         // HUD menampilkan panel ringkasan
    }
}