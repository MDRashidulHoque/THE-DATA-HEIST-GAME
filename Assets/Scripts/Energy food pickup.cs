using System.Collections;
using UnityEngine;

[RequireComponent(typeof(SpriteRenderer), typeof(CircleCollider2D))]
public class EnergyFoodPickup : MonoBehaviour
{
    public float extraSpeed = 2f;
    public float duration = 4f;

    private HeistRunner runner;
    private bool collected;
    private bool boostApplied;
    private float appliedSpeed;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (collected)
            return;

        runner = other.GetComponentInParent<HeistRunner>();

        if (runner == null)
            return;

        collected = true;
        StartCoroutine(ApplyBoost());
    }

    IEnumerator ApplyBoost()
    {
        GetComponent<SpriteRenderer>().enabled = false;
        GetComponent<CircleCollider2D>().enabled = false;

        appliedSpeed = Mathf.Max(0f, extraSpeed);
        runner.runSpeed += appliedSpeed;
        boostApplied = true;

        yield return new WaitForSeconds(Mathf.Max(0f, duration));

        RemoveBoost();
        Destroy(gameObject);
    }

    void RemoveBoost()
    {
        if (!boostApplied)
            return;

        if (runner != null)
            runner.runSpeed -= appliedSpeed;

        boostApplied = false;
    }

    void OnDestroy()
    {
        RemoveBoost();
    }
}
