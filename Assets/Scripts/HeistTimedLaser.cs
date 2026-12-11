using UnityEngine;

[RequireComponent(typeof(BoxCollider2D))]
public class HeistTimedLaser : MonoBehaviour
{
    public SpriteRenderer laserVisual;
    public float onSeconds = 2f;
    public float offSeconds = 2f;
    public int damage = 1;

    private BoxCollider2D hitbox;
    private float timer;
    private bool activeLaser = true;

    void Awake()
    {
        hitbox = GetComponent<BoxCollider2D>();
        hitbox.isTrigger = true;

        ApplyState();
    }

    void Update()
    {
        timer += Time.deltaTime;

        float duration = activeLaser ? onSeconds : offSeconds;

        if (timer >= duration)
        {
            timer = 0f;

            // Switch the laser on or off
            activeLaser = !activeLaser;
            ApplyState();
        }
    }

    void ApplyState()
    {
        // Match the picture and the damage area
        hitbox.enabled = activeLaser;

        if (laserVisual != null)
            laserVisual.enabled = activeLaser;
    }

    void OnTriggerStay2D(Collider2D other)
    {
        if (!activeLaser)
            return;

        HeistHealth health =
            other.GetComponentInParent<HeistHealth>();

        // Hurt the player while the laser is on
        if (health != null)
            health.TakeDamage(damage);
    }
}
