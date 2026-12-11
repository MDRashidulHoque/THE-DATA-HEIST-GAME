using System;
using TMPro;
using UnityEngine;

public class HeistMoney : MonoBehaviour
{
    private enum ItemType
    {
        FloppyDisk,
        Wires,
        BalanceDisplay
    }

    [SerializeField] private ItemType itemType;
    [SerializeField] private TMP_Text balanceText;

    private const string BalanceKey = "HeistMoneyBalance";
    private static event Action BalanceChanged;

    private bool collected;

    private void OnEnable()
    {
        if (itemType != ItemType.BalanceDisplay)
            return;

        if (balanceText == null)
            balanceText = GetComponent<TMP_Text>();

        // Show the saved balance as soon as this screen opens.
        BalanceChanged += UpdateDisplay;
        UpdateDisplay();
    }

    private void OnDisable()
    {
        BalanceChanged -= UpdateDisplay;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (collected || itemType == ItemType.BalanceDisplay)
            return;

        // Only the player can collect this item.
        HeistHealth playerHealth = other.GetComponentInParent<HeistHealth>();

        if (playerHealth == null)
            return;

        collected = true;

        int reward = 100;

        if (itemType == ItemType.Wires)
        {
            reward = 50;
            playerHealth.Heal(1);
        }

        // Both items add to the same balance. Save it before removing the pickup.
        int balance = PlayerPrefs.GetInt(BalanceKey, 0) + reward;
        PlayerPrefs.SetInt(BalanceKey, balance);
        PlayerPrefs.Save();

        BalanceChanged?.Invoke();
        Destroy(gameObject);
    }

    private void UpdateDisplay()
    {
        if (balanceText != null)
            balanceText.text = "$" + PlayerPrefs.GetInt(BalanceKey, 0);
    }
}