using System.Collections;
using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class RunnerAfterimage : MonoBehaviour
{
    public Color trailColor = new Color(0f, 1f, 1f, 0.4f);

    [Min(0.02f)] public float interval = 0.06f;
    [Min(0.05f)] public float lifetime = 0.3f;

    private SpriteRenderer source;
    private Vector3 previousPosition;
    private float nextImageTime;

    void Awake()
    {
        source = GetComponent<SpriteRenderer>();
    }

    void OnEnable()
    {
        previousPosition = transform.position;
        nextImageTime = Time.time;
    }

    void LateUpdate()
    {
        float distance = Vector3.Distance(
            transform.position, previousPosition
        );

        previousPosition = transform.position;

        // Skip when standing still or teleporting back to spawn.
        if (distance < 0.005f || distance > 3f)
            return;

        if (Time.time < nextImageTime || !source.enabled)
            return;

        nextImageTime = Time.time + interval;

        var image = new GameObject("RunnerAfterimage");
        image.transform.SetPositionAndRotation(
            transform.position, transform.rotation
        );
        image.transform.localScale = transform.lossyScale;

        var renderer = image.AddComponent<SpriteRenderer>();
        renderer.sprite = source.sprite;
        renderer.sharedMaterial = source.sharedMaterial;
        renderer.flipX = source.flipX;
        renderer.flipY = source.flipY;
        renderer.sortingLayerID = source.sortingLayerID;
        renderer.sortingOrder = source.sortingOrder - 1;

        float duration = Mathf.Max(0.05f, lifetime);
        Destroy(image, duration);
        StartCoroutine(Fade(renderer, duration));
    }

    IEnumerator Fade(SpriteRenderer renderer, float duration)
    {
        float elapsed = 0f;

        while (renderer != null && elapsed < duration)
        {
            Color color = trailColor;
            color.a *= 1f - elapsed / duration;
            renderer.color = color;

            elapsed += Time.deltaTime;
            yield return null;
        }
    }
}
