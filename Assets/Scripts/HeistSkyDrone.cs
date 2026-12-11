using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D))]
public class HeistSkyDrone : MonoBehaviour
{
    public float patrolDistance = 2f;
    public float patrolSpeed = 1.5f;
    public float hoverHeight = 0.3f;
    public float hoverSpeed = 3f;
    public int damage = 1;

    private Rigidbody2D body;
    private Vector2 startPosition;
    private float flightTime;

    void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        body.bodyType = RigidbodyType2D.Kinematic;
        GetComponent<BoxCollider2D>().isTrigger = true;

        startPosition = body.position;
    }

    void FixedUpdate()
    {
        flightTime += Time.fixedDeltaTime;

        float xOffset = Mathf.PingPong(
            patrolDistance + flightTime * patrolSpeed,
            patrolDistance * 2f
        ) - patrolDistance;

        float yOffset = Mathf.Sin(flightTime * hoverSpeed) * hoverHeight;

        body.MovePosition(startPosition + new Vector2(xOffset, yOffset));
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        HeistHealth health = other.GetComponentInParent<HeistHealth>();

        if (health != null)
            health.TakeDamage(damage);
    }
}
