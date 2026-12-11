using UnityEngine;

[RequireComponent(typeof(CircleCollider2D))]
public class HeistFood : MonoBehaviour
{
    public int healAmount = 1;

    private bool collected;

    void Awake()
    {
        GetComponent<CircleCollider2D>().isTrigger = true;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (collected)
            return;

        HeistHealth playerHealth =
            other.GetComponentInParent<HeistHealth>();

        if (playerHealth == null)
            return;

        collected = true;

        playerHealth.Heal(healAmount);

        gameObject.SetActive(false);
        Destroy(gameObject);
    }
}