using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class CharacterCustomizer : MonoBehaviour
{
    [Header("Layer Karakter Preview")]
    public Image imgKulit;
    public Image imgMata;
    public Image imgHidung;
    public Image imgMulut;
    public Image imgCelana;
    public Image imgBaju;
    public Image imgRambut;

    [Header("UI Scroll View")]
    public Transform contentPanel;
    public GameObject itemButtonPrefab;

    [Header("Daftar Sprite (Tarik gambar ke sini)")]
    public Sprite[] listKulit;
    public Sprite[] listMata;
    public Sprite[] listHidung;
    public Sprite[] listMulut;
    public Sprite[] listCelana;
    public Sprite[] listBaju;
    public Sprite[] listRambut;

    void Start()
    {
        // Saat game dimulai, langsung tampilkan kategori Baju sebagai default
        TampilkanKategori(listBaju, imgBaju);
    }

    // Fungsi ini akan dipanggil oleh tombol kategori (Baju, Rambut, Mata, dll.)
    public void PilihKulit()  { TampilkanKategori(listKulit, imgKulit); }
    public void PilihMata()   { TampilkanKategori(listMata, imgMata); }
    public void PilihHidung() { TampilkanKategori(listHidung, imgHidung); }
    public void PilihMulut()  { TampilkanKategori(listMulut, imgMulut); }
    public void PilihCelana() { TampilkanKategori(listCelana, imgCelana); }
    public void PilihBaju()   { TampilkanKategori(listBaju, imgBaju); }
    public void PilihRambut() { TampilkanKategori(listRambut, imgRambut); }

    void TampilkanKategori(Sprite[] daftarSprite, Image targetLayer)
    {
        // 1. Bersihkan tombol item sebelumnya di Content
        foreach (Transform child in contentPanel)
        {
            Destroy(child.gameObject);
        }

        if (daftarSprite == null || daftarSprite.Length == 0) return;

        // 2. Buat tombol baru sesuai jumlah sprite di kategori ini
        foreach (Sprite sprite in daftarSprite)
        {
            GameObject tombolBaru = Instantiate(itemButtonPrefab, contentPanel);

            // Cari objek "Icon" di dalam prefab ItemButton dan ganti gambarnya
            Image iconImage = tombolBaru.transform.Find("Icon")?.GetComponent<Image>();
            if (iconImage != null)
            {
                iconImage.sprite = sprite;
                iconImage.preserveAspect = true;
            }

            // Saat tombol diklik, ganti gambar di karakter preview
            Button btn = tombolBaru.GetComponent<Button>();
            if (btn != null)
            {
                Sprite selectedSprite = sprite;
                btn.onClick.AddListener(() => {
                    targetLayer.sprite = selectedSprite;
                });
            }
        }
    }
}