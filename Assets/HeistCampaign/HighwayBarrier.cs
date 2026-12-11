using UnityEngine;

public class HighwayBarrier : MonoBehaviour
{
    // This obstacle has no HeistEnemy target. Jump over it.
    void OnTriggerEnter2D(Collider2D other)
    {
        var player=other.GetComponentInParent<HeistHealth>();
        if(player)player.TakeDamage(1);
    }
}
