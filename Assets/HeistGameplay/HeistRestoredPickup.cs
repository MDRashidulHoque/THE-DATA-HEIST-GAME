using UnityEngine;

public class HeistRestoredPickup : MonoBehaviour
{
    public bool heal;
    public int reward;
    public GameObject powerEffect;
    bool collected;
    void OnTriggerEnter2D(Collider2D other){
        var health=other.GetComponentInParent<HeistHealth>();
        if(!health || collected)return;
        collected=true;
        if(heal)health.Heal(1);
        if(reward>0){
            var config=Resources.Load<ScriptableObject>("Encore/Economy");
            var field=config?config.GetType().GetField("walletKey"):null;
            var key=field!=null?field.GetValue(config) as string:null;
            if(!string.IsNullOrEmpty(key)){
                PlayerPrefs.SetInt(key,PlayerPrefs.GetInt(key)+reward);PlayerPrefs.Save();
            }else Debug.LogWarning("Install the Encore Shop with the existing wallet key to enable money rewards.");
        }
        if(powerEffect)powerEffect.SendMessage("OnTriggerEnter2D",other);
        gameObject.SetActive(false);
    }
}
