using UnityEngine;
public class StagePlayerFinder:MonoBehaviour{
    GameObject current;
    float next;
    void LateUpdate(){
        if(current && current.activeInHierarchy)return;
        if(Time.unscaledTime<next)return;next=Time.unscaledTime+.15f;
        foreach(var hp in Object.FindObjectsByType<HeistHealth>(FindObjectsSortMode.None)){
            if(hp.gameObject.scene!=gameObject.scene||!hp.isActiveAndEnabled)continue;
            var body=hp.GetComponentInParent<Rigidbody2D>();if(!body)body=hp.GetComponentInChildren<Rigidbody2D>();
            if(!body)continue;
            var legacy=hp.GetComponent<EncoreRunner>();if(legacy)legacy.enabled=false;
            current=body.gameObject;if(!current.GetComponent<StageAvatar>())current.AddComponent<StageAvatar>();break;
        }
    }
}
