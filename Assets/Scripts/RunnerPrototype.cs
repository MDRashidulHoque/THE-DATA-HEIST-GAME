using UnityEngine;
using UnityEngine.UI;

public class RunnerPrototype : MonoBehaviour
{
    public RectTransform player;
    public RectTransform obstacle;
    public Text statusText;

    public float speed = 360f;
    public float jumpSpeed = 650f;
    public float gravity = 1800f;

    float velocityY;
    float distance;
    bool running;

    readonly Vector2 start = new Vector2(-550f, -200f);

    public void BeginRun()
    {
        player.anchoredPosition = start;
        obstacle.anchoredPosition = new Vector2(650f, -200f);
        velocityY = 0f;
        distance = 0f;
        running = true;
        SetStatus("SPACE: Jump");
    }

    public void StopRun()
    {
        running = false;
    }

    public void Jump()
    {
        if (running && player.anchoredPosition.y <= start.y + 0.1f)
            velocityY = jumpSpeed;
    }

    void Update()
    {
        if (!running)
            return;

        bool jumpPressed = false;

#if ENABLE_INPUT_SYSTEM
        var keyboard = UnityEngine.InputSystem.Keyboard.current;
        jumpPressed = keyboard != null &&
                      keyboard.spaceKey.wasPressedThisFrame;
#else
        jumpPressed = Input.GetKeyDown(KeyCode.Space);
#endif

        if (jumpPressed)
            Jump();

        float dt = Time.deltaTime;
        distance += speed * dt;

        Vector2 position = player.anchoredPosition;
        velocityY -= gravity * dt;
        position.y += velocityY * dt;

        if (position.y < start.y)
        {
            position.y = start.y;
            velocityY = 0f;
        }

        player.anchoredPosition = position;
        obstacle.anchoredPosition += Vector2.left * speed * dt;

        if (Overlaps(player, obstacle))
        {
            running = false;
            SetStatus("HIT! Press BACK, then PLAY to retry.");
            return;
        }

        if (distance >= 6000f)
        {
            running = false;
            SetStatus("LEVEL COMPLETE! Data Shard secured.");
            return;
        }

        if (obstacle.anchoredPosition.x < -800f)
        {
            obstacle.anchoredPosition = new Vector2(
                Random.Range(650f, 950f), -200f);
        }
    }

    static bool Overlaps(RectTransform a, RectTransform b)
    {
        Vector2 difference = a.anchoredPosition - b.anchoredPosition;
        Vector2 halfSize = (a.rect.size + b.rect.size) * 0.5f;

        return Mathf.Abs(difference.x) < halfSize.x &&
               Mathf.Abs(difference.y) < halfSize.y;
    }

    void SetStatus(string message)
    {
        if (statusText != null)
            statusText.text = message;
    }
}
