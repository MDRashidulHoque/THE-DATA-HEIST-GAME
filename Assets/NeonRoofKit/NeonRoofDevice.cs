using UnityEngine;
using UnityEngine.SceneManagement;

namespace DataHeist.Rooftops
{
    public class NeonRoofDevice : MonoBehaviour
    {
        public enum Device { Scanner, Turret, Battery, FallZone }
        public Device kind;
        public SpriteRenderer art;
        public Transform player;
        private Vector3 home;
        private float clock;
        private bool spent;
        private static float boostUntil;
        private static int boostScene;
        public static float StarCooldownMultiplier =>
            SceneManager.GetActiveScene().handle == boostScene && Time.time < boostUntil ? 0.5f : 1f;

        void Start()
        {
            home = transform.position;
            if (kind == Device.Battery) boostUntil = 0f;
        }

        void FixedUpdate()
        {
            if (kind == Device.Scanner)
            {
                Vector3 offset = new Vector3(Mathf.Sin(Time.fixedTime * 1.6f) * 1.3f,
                    Mathf.Sin(Time.fixedTime * 2f) * 0.35f, 0f);
                GetComponent<Rigidbody2D>().MovePosition(home + offset);
            }
            if (kind != Device.Turret || !player) return;
            float ahead = transform.position.x - player.position.x;
            if (ahead < -1f || ahead > 12f) { clock = 0f; art.color = Color.white; return; }
            clock += Time.fixedDeltaTime;
            // The light turns pink before the pulse leaves.
            art.color = clock >= 0.55f ? Color.magenta : Color.white;
            if (clock < 1.2f) return;
            clock = 0f;
            GameObject pulse = new GameObject("Relay pulse");
            pulse.transform.position = transform.position + Vector3.left * 0.8f;
            var renderer = pulse.AddComponent<SpriteRenderer>();
            renderer.sprite = pulseSprite;
            renderer.color = new Color(1f, 0.14f, 0.48f);
            renderer.sortingOrder = 12;
            pulse.transform.localScale = new Vector3(0.68f, 0.16f, 1f) / pulseSprite.bounds.size.x;
            pulse.AddComponent<BoxCollider2D>().isTrigger = true;
            var rb = pulse.AddComponent<Rigidbody2D>();
            rb.bodyType = RigidbodyType2D.Kinematic;
            pulse.AddComponent<NeonRoofPulse>();
            Destroy(pulse, 2f);
        }
        public Sprite pulseSprite;

        void OnTriggerEnter2D(Collider2D hit)
        {
            var health = hit.GetComponentInParent<HeistHealth>();
            if (!health || spent) return;
            if (kind == Device.Battery)
            {
                spent = true;
                boostScene = gameObject.scene.handle;
                boostUntil = Time.time + 8f;
                gameObject.SetActive(false);
            }
            else if (kind == Device.FallZone)
            {
                spent = true;
                Time.timeScale = 1f;
                SceneManager.LoadScene(SceneManager.GetActiveScene().name);
            }
            else health.TakeDamage(1);
        }
    }
}
