using UnityEngine;
public class EncoreHeart : MonoBehaviour
{
    public float speed=19f;
    void Update(){
        float distance=speed*Time.deltaTime;if(distance<=0)return;
        foreach(var hit in Physics2D.CircleCastAll(transform.position,.22f,Vector2.right,distance)){
            if(hit.collider.GetComponentInParent<HighwayBarrier>()){Destroy(gameObject);return;}
            var target=hit.collider.GetComponentInParent<HeistEnemy>();
            if(!target)continue;
            target.gameObject.SetActive(false);Destroy(gameObject);return;
        }
        transform.position+=Vector3.right*distance;
    }
}
