using UnityEngine;

[RequireComponent(typeof(BoxCollider2D))]
public class HeistCrouch : MonoBehaviour
{
    [SerializeField] private SpriteRenderer playerRenderer;
    [SerializeField] private Sprite crouchSprite;
    [SerializeField, Range(0.25f, 0.9f)] private float crouchHeight = 0.5f;

    private BoxCollider2D hitbox;
    private Vector2 standingSize;
    private Vector2 standingOffset;
    private Sprite standingSprite;
    private bool isCrouching;

    private void Awake()
    {
        // Save the original hitbox and sprite.
        hitbox = GetComponent<BoxCollider2D>();
        standingSize = hitbox.size;
        standingOffset = hitbox.offset;

        if (playerRenderer == null)
            playerRenderer = GetComponentInChildren<SpriteRenderer>();

        if (playerRenderer != null)
            standingSprite = playerRenderer.sprite;
    }

    private void Update()
    {
        bool wantsToCrouch = CrouchHeld();

        // Only change the hitbox when the player presses or releases the key.
        if (wantsToCrouch != isCrouching)
            SetCrouch(wantsToCrouch);
    }

    private void SetCrouch(bool crouching)
    {
        isCrouching = crouching;

        float height = crouching
            ? standingSize.y * crouchHeight
            : standingSize.y;

        hitbox.size = new Vector2(standingSize.x, height);

        // Keep the bottom of the hitbox in the same place.
        float offsetY = standingOffset.y - (standingSize.y - height) / 2f;
        hitbox.offset = new Vector2(standingOffset.x, offsetY);

        if (playerRenderer != null && crouchSprite != null)
            playerRenderer.sprite = crouching ? crouchSprite : standingSprite;
    }

    private bool CrouchHeld()
    {
#if ENABLE_INPUT_SYSTEM
        var keyboard = UnityEngine.InputSystem.Keyboard.current;
        return keyboard != null &&
               (keyboard.downArrowKey.isPressed || keyboard.sKey.isPressed);
#else
        return Input.GetKey(KeyCode.DownArrow) || Input.GetKey(KeyCode.S);
#endif
    }
}
