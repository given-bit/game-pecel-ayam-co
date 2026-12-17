using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "PecelAyam/Day Config")]
public class DayConfig : ScriptableObject
{
    public int day = 1;
    public float dayDuration = 150f;                 // detik nyata dari pagi ke sore
    public List<IngredientType> baseItems;           // selalu ada di pesanan
    public List<IngredientType> optionalItems;       // 50% muncul
    public float patience = 35f;
    public int pricePerItem = 5000;
    public int tipMax = 5000;                        // bonus kalau cepat
    public float respawnMin = 1.5f, respawnMax = 3f;
}