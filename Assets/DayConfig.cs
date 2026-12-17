using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "PecelAyam/Day Config")]
public class DayConfig : ScriptableObject
{
    public int day = 1;
    public float dayDuration = 180f;                 // batas waktu nyata pagi → sore

    [Header("Pelanggan")]
    public int customersMin = 5;                     // jumlah pelanggan hari ini diundi 5..7
    public int customersMax = 7;

    [Header("Isi pesanan (acak per pelanggan)")]
    public List<IngredientType> baseItems;           // SELALU ada di tiap pesanan
    public List<IngredientType> optionalItems;       // pilihan acak, hanya menu yang sudah terbuka
    public int minExtra = 1;                         // berapa bahan dari optionalItems yang diambil
    public int maxExtra = 2;

    [Header("Kesulitan & uang")]
    public float patience = 35f;
    public int pricePerItem = 50;
    public int tipMax = 3;
    public float respawnMin = 1.5f, respawnMax = 3f;
}