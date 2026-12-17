using System;
using System.Text.RegularExpressions;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    [Header("Tombol utama")]
    [SerializeField] private Button startButton;
    [SerializeField] private Button settingsButton;
    [SerializeField] private Button exitButton;

    [Header("Nama warung (opsional)")]
    [SerializeField] private bool askShopName = true;      // false = START langsung ke gameplay
    [SerializeField] private GameObject namePanel;
    [SerializeField] private TMP_InputField nameInput;
    [SerializeField] private TMP_Text errorText;
    [SerializeField] private Button confirmNameButton;
    [SerializeField] private Button cancelNameButton;

    [Header("Pengaturan")]
    [SerializeField] private SettingsPanel settingsPanel;

    [Header("Keluar (opsional)")]
    [SerializeField] private GameObject exitConfirmPanel;  // kosongkan = EXIT langsung keluar
    [SerializeField] private Button exitYesButton;
    [SerializeField] private Button exitNoButton;

    [Header("Scene")]
    [SerializeField] private string gameplaySceneName = "Gameplay";

    void Start()
    {
        Time.timeScale = 1f;
        SettingsPanel.ApplySaved();                         // volume dan kualitas tersimpan langsung berlaku

        // hanya piksel gambar yang bisa diklik (butuh Read/Write di sprite)
        foreach (var b in new[] { startButton, settingsButton, exitButton })
            if (b != null && b.image != null) b.image.alphaHitTestMinimumThreshold = 0.1f;

        startButton.onClick.AddListener(OnStartClicked);
        settingsButton.onClick.AddListener(() => settingsPanel.Open());
        exitButton.onClick.AddListener(OnExitClicked);

        if (namePanel != null)
        {
            namePanel.SetActive(false);
            confirmNameButton.onClick.AddListener(OnConfirmName);
            cancelNameButton.onClick.AddListener(() => namePanel.SetActive(false));
            nameInput.onValueChanged.AddListener(_ => errorText.text = "");
        }

        if (exitConfirmPanel != null)
        {
            exitConfirmPanel.SetActive(false);
            exitYesButton.onClick.AddListener(Quit);
            exitNoButton.onClick.AddListener(() => exitConfirmPanel.SetActive(false));
        }
    }

    void Update()
    {
        // Esc menutup panel yang sedang terbuka
        if (!Input.GetKeyDown(KeyCode.Escape)) return;
        if (namePanel != null && namePanel.activeSelf) namePanel.SetActive(false);
        else if (exitConfirmPanel != null && exitConfirmPanel.activeSelf) exitConfirmPanel.SetActive(false);
        else if (settingsPanel != null && settingsPanel.gameObject.activeSelf) settingsPanel.Close();
    }

    // ---------- START ----------
    void OnStartClicked()
    {
        if (askShopName && namePanel != null)
        {
            errorText.text = "";
            namePanel.SetActive(true);
            nameInput.ActivateInputField();
        }
        else BeginGame();
    }

    void OnConfirmName()
    {
        try
        {
            PlayerPrefs.SetString("warung", Validate(nameInput.text));
            BeginGame();
        }
        catch (ArgumentException e)
        {
            errorText.text = e.Message;                     // pesan validasi tampil di layar
        }
    }

    static string Validate(string input)
    {
        string n = input.Trim();
        if (n.Length == 0)
            throw new ArgumentException("Nama warung tidak boleh kosong.");
        if (n.Length < 3 || n.Length > 20)
            throw new ArgumentException("Nama warung harus 3 sampai 20 karakter.");
        if (!Regex.IsMatch(n, @"^[A-Za-z0-9 ]+$"))
            throw new ArgumentException("Hanya boleh huruf, angka, dan spasi.");
        return n;
    }

    void BeginGame()
    {
        GameManager.NewGame();                              // hari 1, uang 0
        SceneManager.LoadScene(gameplaySceneName);
    }

    // ---------- EXIT ----------
    void OnExitClicked()
    {
        if (exitConfirmPanel != null) exitConfirmPanel.SetActive(true);
        else Quit();
    }

    void Quit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;    // di editor: hentikan Play
#else
        Application.Quit();
#endif
    }
}