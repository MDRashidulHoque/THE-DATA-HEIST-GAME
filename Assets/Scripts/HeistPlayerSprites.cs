using UnityEngine;

[RequireComponent(typeof(BoxCollider2D))]
public class HeistPlayerSprites : MonoBehaviour
{
    [System.Serializable]
    private class SpriteSet
    {
        public Sprite run;
        public Sprite jump;
        public Sprite crouch;
        public Sprite attack;
    }

    [SerializeField] private SpriteRenderer playerRenderer;
    [SerializeField] private SpriteSet dataRunner = new SpriteSet();
    [SerializeField] private SpriteSet ninjaBoy = new SpriteSet();
    [SerializeField] private SpriteSet swagGirl = new SpriteSet();
    [SerializeField] private float attackPoseDuration = 0.18f;

    private readonly ContactPoint2D[] contacts = new ContactPoint2D[8];
    private BoxCollider2D hitbox;
    private SpriteSet selected;
    private float standingHeight;
    private float attackPoseUntil;

    private void Awake()
    {
        hitbox = GetComponent<BoxCollider2D>();
        standingHeight = hitbox.size.y;

        if (playerRenderer == null)
            playerRenderer = GetComponentInChildren<SpriteRenderer>();

        // Pick the sprites for the character saved by the Shop.
        int characterId = PlayerPrefs.GetInt(HeistShop.CharacterKey, 0);
        selected = dataRunner;

        if (characterId == 1)
            selected = ninjaBoy;
        else if (characterId == 2)
            selected = swagGirl;
    }

    public void ShowAttackPose()
    {
        attackPoseUntil = Time.time + attackPoseDuration;
    }

    private void LateUpdate()
    {
        if (playerRenderer == null)
            return;

        Sprite pose = selected.run;

        // Show the attack first, then return to the current movement pose.
        if (selected.attack != null && Time.time < attackPoseUntil)
            pose = selected.attack;
        else if (!IsGrounded())
            pose = selected.jump != null ? selected.jump : selected.run;
        else if (hitbox.size.y < standingHeight - 0.01f)
            pose = selected.crouch != null ? selected.crouch : selected.run;

        if (pose != null)
            playerRenderer.sprite = pose;
    }

    private bool IsGrounded()
    {
        int count = hitbox.GetContacts(contacts);

        for (int i = 0; i < count; i++)
        {
            if (contacts[i].normal.y > 0.5f)
                return true;
        }

        return false;
    }
}