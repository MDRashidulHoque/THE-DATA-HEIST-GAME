using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D))]
public class HeistDoubleJump : MonoBehaviour
{
    [SerializeField] private float doubleJumpSpeed = 10f;

    private readonly ContactPoint2D[] contacts = new ContactPoint2D[8];
    private Rigidbody2D body;
    private BoxCollider2D playerCollider;
    private bool usedAirJump;

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        playerCollider = GetComponent<BoxCollider2D>();
    }

    private void Update()
    {
        if (Time.timeScale == 0f)
            return;

        if (IsOnGround())
        {
            usedAirJump = false;
            return;
        }

        if (usedAirJump || !JumpPressed())
            return;

        Vector2 velocity = body.linearVelocity;
        velocity.y = doubleJumpSpeed;
        body.linearVelocity = velocity;
        usedAirJump = true;
    }

    private bool IsOnGround()
    {
        int count = playerCollider.GetContacts(contacts);

        for (int i = 0; i < count; i++)
        {
            if (contacts[i].normal.y > 0.5f)
                return true;
        }

        return false;
    }

    private bool JumpPressed()
    {
#if ENABLE_INPUT_SYSTEM
        var keyboard = UnityEngine.InputSystem.Keyboard.current;
        return keyboard != null && keyboard.spaceKey.wasPressedThisFrame;
#else
        return Input.GetKeyDown(KeyCode.Space);
#endif
    }
}