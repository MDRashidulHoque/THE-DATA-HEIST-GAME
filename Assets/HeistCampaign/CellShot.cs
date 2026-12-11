using UnityEngine;

public class CellShot : MonoBehaviour
{
    void Update()
    {
        float step=24*Time.deltaTime;
        if(step<=0)return;
        foreach(var hit in Physics2D.CircleCastAll(transform.position,.16f,Vector2.right,step)){
            if(hit.collider.GetComponentInParent<HighwayBarrier>()){Destroy(gameObject);return;}
            var enemy=hit.collider.GetComponentInParent<HeistEnemy>();
            if(!enemy)continue;
            enemy.gameObject.SetActive(false);Destroy(gameObject);return;
        }
        transform.position+=Vector3.right*step;
    }
}
