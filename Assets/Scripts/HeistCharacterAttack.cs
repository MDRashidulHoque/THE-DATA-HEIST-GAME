using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HeistCharacterAttack : MonoBehaviour
{
    [SerializeField] private Transform attackPoint;
    [SerializeField] private Sprite ninjaStarSprite;
    [SerializeField] private Sprite blasterShotSprite;

    private HeistPlayerSprites playerSprites;
    private int characterId;
    private float nextAttackTime;

    private void Awake()
    {
        playerSprites = GetComponent<HeistPlayerSprites>();

        // Read the character selected in the Shop.
        characterId = PlayerPrefs.GetInt(HeistShop.CharacterKey, 0);
    }

    private void Update()
    {
        if (Time.timeScale == 0f || Time.time < nextAttackTime || !AttackPressed())
            return;

        if (characterId == 1)
            Fire(ninjaStarSprite, 16f, 0.45f, 720f);
        else if (characterId == 2)
            Fire(blasterShotSprite, 24f, 0.25f, 0f);
    }

    private void Fire(Sprite sprite, float speed, float cooldown, float spin)
    {
        if (attackPoint == null || sprite == null)
        {
            Debug.LogWarning("Assign Attack Point and the projectile sprites.", this);
            return;
        }

        nextAttackTime = Time.time + cooldown;

        GameObject shot = new GameObject("Player Shot");
        shot.transform.position = attackPoint.position;

        SpriteRenderer visual = shot.AddComponent<SpriteRenderer>();
        visual.sprite = sprite;
        visual.sortingOrder = 10;

        // Keep the projectile small even if the PNG is large.
        float width = Mathf.Max(sprite.bounds.size.x, 0.01f);
        shot.transform.localScale = Vector3.one * (0.4f / width);

        if (playerSprites != null)
            playerSprites.ShowAttackPose();

        Destroy(shot, 1f);
        StartCoroutine(MoveShot(shot, speed, spin));
    }

    private IEnumerator MoveShot(GameObject shot, float speed, float spin)
    {
        ContactFilter2D filter = new ContactFilter2D();
        filter.useTriggers = true;

        List<RaycastHit2D> hits = new List<RaycastHit2D>(8);

        while (shot != null)
        {
            float distance = speed * Time.deltaTime;

            if (distance > 0f)
            {
                hits.Clear();

                // Check the whole path so fast shots can hit enemies.
                Physics2D.CircleCast(
                    (Vector2)shot.transform.position,
                    0.15f,
                    Vector2.right,
                    filter,
                    hits,
                    distance
                );

                for (int i = 0; i < hits.Count; i++)
                {
                    Collider2D hit = hits[i].collider;

                    if (hit == null)
                        continue;

                    // Only objects with HeistEnemy can be defeated.
                    HeistEnemy enemy = hit.GetComponentInParent<HeistEnemy>();

                    if (enemy == null)
                        continue;

                    enemy.gameObject.SetActive(false);
                    Destroy(shot);
                    yield break;
                }

                shot.transform.position += Vector3.right * distance;
                shot.transform.Rotate(0f, 0f, spin * Time.deltaTime);
            }

            yield return null;
        }
    }

    private bool AttackPressed()
    {
#if ENABLE_INPUT_SYSTEM
        var keyboard = UnityEngine.InputSystem.Keyboard.current;
        return keyboard != null && keyboard.fKey.wasPressedThisFrame;
#else
        return Input.GetKeyDown(KeyCode.F);
#endif
    }
}