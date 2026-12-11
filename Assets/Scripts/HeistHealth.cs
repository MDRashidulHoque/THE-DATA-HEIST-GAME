using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class HeistHealth : MonoBehaviour
{
    public int maxHealth = 3;
    public TMP_Text healthText;

    private int currentHealth;
    private float nextDamageTime;
    private bool dead;

    void Start()
    {
        currentHealth = maxHealth;
        UpdateText();
    }

    public void TakeDamage(int amount)
    {
        if (dead || amount <= 0)
            return;

        if (Time.time < nextDamageTime)
            return;

        currentHealth = Mathf.Max(0, currentHealth - amount);

        nextDamageTime = Time.time + 1.5f;
        UpdateText();

        if (currentHealth == 0)
        {
            dead = true;

            SceneManager.LoadScene(
                SceneManager.GetActiveScene().buildIndex
            );
        }
    }

    public bool Heal(int amount)
    {
        if (dead || amount <= 0 || currentHealth >= maxHealth)
            return false;

        currentHealth = Mathf.Min(
            maxHealth, currentHealth + amount
        );

        UpdateText();
        return true;
    }

    void UpdateText()
    {
        if (healthText != null)
        {
            healthText.text =
                "HEALTH: " + currentHealth + "/" + maxHealth;
        }
    }
}