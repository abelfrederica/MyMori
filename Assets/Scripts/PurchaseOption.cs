
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class PurchaseOption : MonoBehaviour
{
    [Header("Purchase Panel")]
    public GameObject confirmationPanel;

    [Header("Buttons")]
    public Button optionCButton;
    public Button noButton;
    public Button yesButton;

    [Header("Purchase Settings")]
    public int optionPrice = 200;
    public string destinationScene = "OptionCPage";

    private const string COIN_KEY = "MyMoriCoins";
    private const string UNLOCK_KEY = "OptionCUnlocked";

    // TRUE hanya untuk testing reset pembelian.
    // Setelah selesai testing, ubah menjadi FALSE.
    private const bool RESET_FOR_TESTING = true;

    private void Start()
    {
        Debug.Log("PurchaseOption Started!");

        // Reset status pembelian untuk testing
        if (RESET_FOR_TESTING)
        {
            PlayerPrefs.DeleteKey(UNLOCK_KEY);
            PlayerPrefs.Save();

            Debug.Log("Option C purchase status reset!");
        }

        // Periksa referensi
        if (confirmationPanel == null ||
            optionCButton == null ||
            noButton == null ||
            yesButton == null)
        {
            Debug.LogError(
                "PurchaseOption: Ada referensi yang belum diisi!"
            );
            return;
        }

        // Sembunyikan popup saat awal
        confirmationPanel.SetActive(false);

        // Hindari listener ganda
        optionCButton.onClick.RemoveListener(OpenConfirmation);
        noButton.onClick.RemoveListener(CloseConfirmation);
        yesButton.onClick.RemoveListener(ConfirmPurchase);

        // Hubungkan tombol Option C
        optionCButton.onClick.AddListener(OpenConfirmation);

        // Hubungkan tombol No
        noButton.onClick.AddListener(CloseConfirmation);

        // Hubungkan tombol Yes
        yesButton.onClick.AddListener(ConfirmPurchase);

        Debug.Log("All button listeners connected!");
    }

    // =====================================
    // OPTION C BUTTON
    // =====================================

    public void OpenConfirmation()
    {
        Debug.Log("OPTION C BUTTON BERHASIL DIKLIK!");

        // Jika sudah pernah dibeli
        if (PlayerPrefs.GetInt(UNLOCK_KEY, 0) == 1)
        {
            Debug.Log("Option C already unlocked!");

            OpenOptionC();
            return;
        }

        // Jika belum dibeli, tampilkan popup
        confirmationPanel.SetActive(true);

        // Pastikan popup berada di depan
        confirmationPanel.transform.SetAsLastSibling();

        Debug.Log("Purchase confirmation opened!");
    }

    // =====================================
    // NO BUTTON
    // =====================================

    public void CloseConfirmation()
    {
        confirmationPanel.SetActive(false);

        Debug.Log("Purchase cancelled!");
    }

    // =====================================
    // YES BUTTON
    // =====================================

    public void ConfirmPurchase()
    {
        Debug.Log("YES BUTTON BERHASIL DIKLIK!");

        // Ambil saldo koin terbaru
        int coins = PlayerPrefs.GetInt(COIN_KEY, 500);

        Debug.Log("Current coins: " + coins);

        // Periksa saldo
        if (coins < optionPrice)
        {
            Debug.Log("Not enough coins!");
            return;
        }

        // Kurangi koin
        coins -= optionPrice;

        PlayerPrefs.SetInt(COIN_KEY, coins);

        // Simpan status unlock permanen
        PlayerPrefs.SetInt(UNLOCK_KEY, 1);

        PlayerPrefs.Save();

        Debug.Log("Option C purchased successfully!");
        Debug.Log("Remaining coins: " + coins);

        // Tutup popup
        confirmationPanel.SetActive(false);

        // Masuk ke Option C
        OpenOptionC();
    }

    // =====================================
    // OPEN OPTION C SCENE
    // =====================================

    private void OpenOptionC()
    {
        Debug.Log("Opening scene: " + destinationScene);

        SceneManager.LoadScene(destinationScene);
    }

    // =====================================
    // RESET FOR TESTING
    // =====================================

    public void ResetPurchaseForTesting()
    {
        PlayerPrefs.DeleteKey(UNLOCK_KEY);
        PlayerPrefs.Save();

        Debug.Log("Option C unlock status reset!");
    }

    // =====================================
    // CLEANUP
    // =====================================

    private void OnDestroy()
    {
        if (optionCButton != null)
            optionCButton.onClick.RemoveListener(OpenConfirmation);

        if (noButton != null)
            noButton.onClick.RemoveListener(CloseConfirmation);

        if (yesButton != null)
            yesButton.onClick.RemoveListener(ConfirmPurchase);
    }
}
