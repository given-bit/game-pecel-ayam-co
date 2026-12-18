using UnityEngine;

[CreateAssetMenu(menuName = "PecelAyam/Customer Profile")]
public class CustomerProfile : ScriptableObject
{
    public string customerName;
    public Sprite sprite;         // gambar karakter pelanggan
    public int UnlockDay = 1;     // hari ke berapa karakter ini mulai muncul (1 = langsung ada)
}