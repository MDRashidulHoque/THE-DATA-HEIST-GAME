using UnityEngine;

public class HeistFloat : MonoBehaviour
{
    public float height = 0.15f;
    public float speed = 3f;

    private Vector3 startPosition;
    private float timer;

    void OnEnable()
    {
        // Remember where the food starts
        startPosition = transform.localPosition;
        timer = 0f;
    }

    void Update()
    {
        // Count the time while the game runs
        timer += Time.deltaTime;

        // Make a smooth up and down movement
        float offset = Mathf.Sin(timer * speed) * height;

        // Move around the starting position
        transform.localPosition =
            startPosition + Vector3.up * offset;
    }

    void OnDisable()
    {
        // Put it back so the starting position stays the same
        transform.localPosition = startPosition;
    }
}