using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ShopManager : MonoBehaviour
{
    public static ShopManager Instance { get; private set; }

    [Header("UI References")]
    public GameObject shopPanel;
    public TextMeshProUGUI coinDisplayText;
    public TextMeshProUGUI itemNameText;
    public TextMeshProUGUI itemDescText;
    public TextMeshProUGUI itemCostText;
    public Button buyButton;

    private TreasureChest _currentChest;

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;

        if (shopPanel != null) shopPanel.SetActive(false);
        if (buyButton != null) buyButton.onClick.AddListener(Buy);
    }

    public void OpenShop(TreasureChest chest)
    {
        _currentChest = chest;
        if (shopPanel != null) shopPanel.SetActive(true);

        if (itemNameText != null) itemNameText.text = chest.ItemName;
        if (itemDescText != null) itemDescText.text = chest.ItemDesc;
        if (itemCostText != null) itemCostText.text = chest.ItemCost + " coins";
        if (buyButton != null) buyButton.interactable = !chest.Purchased;
        if (itemDescText != null && chest.Purchased) itemDescText.text = "Already purchased!";

        UpdateCoins();

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void CloseShop()
    {
        _currentChest = null;
        if (shopPanel != null) shopPanel.SetActive(false);
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Buy()
    {
        if (_currentChest == null) return;
        if (!GameManager.Instance.SpendCoins(_currentChest.ItemCost)) return;

        _currentChest.ApplyPurchase();
        if (buyButton != null) buyButton.interactable = false;
        if (itemDescText != null) itemDescText.text = "Purchased!";
        UpdateCoins();
    }

    void UpdateCoins()
    {
        if (coinDisplayText != null && GameManager.Instance != null)
            coinDisplayText.text = "Coins: " + GameManager.Instance.Coins;
    }
}
