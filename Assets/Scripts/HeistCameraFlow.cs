using UnityEngine;

public class HeistCameraFollow : MonoBehaviour
{
    public Transform target;
    public float lookAhead = 4f;

    void LateUpdate()
    {
        if (target == null)
            return;

        transform.position = new Vector3(
            target.position.x + lookAhead,
            2f,
            -10f
        );
    }
}
