using UnityEngine;
using TMPro;

public class TreasureChest : MonoBehaviour
{
    public float interactRadius = 4f;
    public AudioClip openSound;

    public string ItemName { get; private set; }
    public string ItemDesc { get; private set; }
    public int ItemCost { get; private set; }
    public bool Purchased { get; private set; }

    private Transform _player;
    private PlayerHealth _playerHealth;
    private GunController _gun;
    private TextMeshProUGUI _promptText;
    private AudioSource _audio;
    private bool _shopOpen;

    private System.Action _buyAction;

    void Start()
    {
        GameObject playerObj = GameObject.FindWithTag("Player");
        if (playerObj != null)
        {
            _player = playerObj.transform;
            _playerHealth = playerObj.GetComponentInChildren<PlayerHealth>();
        }

        _gun = FindObjectOfType<GunController>();

        _audio = gameObject.AddComponent<AudioSource>();
        _audio.spatialBlend = 0f;
        _audio.playOnAwake = false;

        // Find the prompt text in the HUD by name
        GameObject promptObj = GameObject.Find("ChestPromptText");
        if (promptObj != null) _promptText = promptObj.GetComponent<TextMeshProUGUI>();
        if (_promptText != null) _promptText.gameObject.SetActive(false);

        PickRandomItem();
    }

    void PickRandomItem()
    {
        int roll = Random.Range(0, 4);
        switch (roll)
        {
            case 0:
                ItemName = "Health Pack";
                ItemDesc = "Restore 50 HP";
                ItemCost = 20;
                _buyAction = () => _playerHealth?.Heal(50f);
                break;
            case 1:
                ItemName = "Ammo Pack";
                ItemDesc = "Refill reserve ammo";
                ItemCost = 15;
                _buyAction = () => _gun?.RefillAmmo();
                break;
            case 2:
                ItemName = "Damage Boost";
                ItemDesc = "+10 gun damage permanently";
                ItemCost = 40;
                _buyAction = () => { if (_gun != null) _gun.damage += 10f; };
                break;
            case 3:
                ItemName = "Speed Boost";
                ItemDesc = "+1 movement speed permanently";
                ItemCost = 35;
                _buyAction = () =>
                {
                    PlayerController pc = _player?.GetComponent<PlayerController>();
                    if (pc != null) { pc.walkSpeed += 1f; pc.sprintSpeed += 1f; }
                };
                break;
        }
    }

    public void ApplyPurchase()
    {
        Purchased = true;
        _buyAction?.Invoke();
    }

    void Update()
    {
        if (_player == null) return;

        Vector3 flat = _player.position - transform.position;
        flat.y = 0f;
        bool inRange = flat.magnitude <= interactRadius;

        if (_promptText != null)
            _promptText.gameObject.SetActive(inRange && !_shopOpen && !Purchased);

        if (inRange && !Purchased && Input.GetKeyDown(KeyCode.E))
        {
            if (_shopOpen) { ShopManager.Instance?.CloseShop(); _shopOpen = false; }
            else { if (openSound != null) _audio.PlayOneShot(openSound); ShopManager.Instance?.OpenShop(this); _shopOpen = true; }
        }

        if (_shopOpen && Input.GetKeyDown(KeyCode.Escape))
        {
            ShopManager.Instance?.CloseShop();
            _shopOpen = false;
        }
    }

    void OnDestroy()
    {
        if (_shopOpen) ShopManager.Instance?.CloseShop();
        if (_promptText != null) _promptText.gameObject.SetActive(false);
    }
}
