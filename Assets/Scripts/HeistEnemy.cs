using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(BoxCollider2D))]
public class HeistEnemy : MonoBehaviour
{
    public float speed = 1.5f;
    public float patrolDistance = 2f;
    public int damage = 1;

    private Rigidbody2D body;
    private float startX;
    private int direction = 1;

    void Awake()
    {
        body = GetComponent<Rigidbody2D>();

        body.bodyType = RigidbodyType2D.Kinematic;
        body.gravityScale = 0f;

        GetComponent<BoxCollider2D>().isTrigger = true;

        startX = body.position.x;
    }

    void FixedUpdate()
    {
        Vector2 position = body.position;

        position.x += direction * speed * Time.fixedDeltaTime;

        if (position.x >= startX + patrolDistance)
        {
            position.x = startX + patrolDistance;
            direction = -1;
        }
        else if (position.x <= startX - patrolDistance)
        {
            position.x = startX - patrolDistance;
            direction = 1;
        }

        body.MovePosition(position);
    }

    void OnTriggerStay2D(Collider2D other)
    {
        HeistHealth health =
            other.GetComponentInParent<HeistHealth>();

        if (health != null)
            health.TakeDamage(damage);
    }
}