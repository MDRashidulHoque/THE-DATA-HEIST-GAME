using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D))]
public class HeistRunner : MonoBehaviour
{
    public float runSpeed = 8f;
    public float jumpSpeed = 12f;

    private Rigidbody2D body;
    private BoxCollider2D hitbox;
    private ContactFilter2D groundFilter;

    private readonly RaycastHit2D[] hits = new RaycastHit2D[8];
    private Vector2 spawnPoint;
    private float jumpBuffer;

    void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        hitbox = GetComponent<BoxCollider2D>();
        spawnPoint = body.position;

        groundFilter = new ContactFilter2D();
        groundFilter.NoFilter();
        groundFilter.useTriggers = false;
    }

    void Update()
    {
#if ENABLE_INPUT_SYSTEM
        var keyboard = UnityEngine.InputSystem.Keyboard.current;
        bool jumpPressed = keyboard != null &&
                           keyboard.spaceKey.wasPressedThisFrame;
#else
        bool jumpPressed = Input.GetKeyDown(KeyCode.Space);
#endif

        if (jumpPressed)
            jumpBuffer = 0.12f;
    }

    void FixedUpdate()
    {
        if (body.position.y < -10f)
        {
            body.position = spawnPoint;
            body.linearVelocity = Vector2.zero;
            jumpBuffer = 0f;
            return;
        }

        Vector2 velocity = body.linearVelocity;
        velocity.x = runSpeed;

        if (jumpBuffer > 0f && velocity.y <= 0.1f && IsGrounded())
        {
            velocity.y = jumpSpeed;
            jumpBuffer = 0f;
        }

        jumpBuffer = Mathf.Max(0f, jumpBuffer - Time.fixedDeltaTime);
        body.linearVelocity = velocity;
    }

    bool IsGrounded()
    {
        int count = hitbox.Cast(
            Vector2.down, groundFilter, hits, 0.08f
        );

        for (int i = 0; i < count; i++)
        {
            if (hits[i].normal.y > 0.5f)
                return true;
        }

        return false;
    }
}