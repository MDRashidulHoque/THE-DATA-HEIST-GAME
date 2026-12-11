using UnityEngine;
namespace DataHeist.Rooftops
{
    public class NeonRoofPulse : MonoBehaviour
    {
        private Rigidbody2D body;
        private bool hitPlayer;
        void Awake() { body = GetComponent<Rigidbody2D>(); }
        void FixedUpdate() { body.MovePosition(body.position + Vector2.left * (6f * Time.fixedDeltaTime)); }
        void OnTriggerEnter2D(Collider2D hit)
        {
            var health = hit.GetComponentInParent<HeistHealth>();
            if (!health || hitPlayer) return;
            hitPlayer = true;
            health.TakeDamage(1);
            Destroy(gameObject);
        }
    }
}
