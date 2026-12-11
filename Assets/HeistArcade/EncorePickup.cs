using UnityEngine;
public class EncorePickup : MonoBehaviour
{
    public int kind;
    public GameObject powerEffect;
    bool collected;
    void OnTriggerEnter2D(Collider2D other){
        var hp=other.GetComponentInParent<HeistHealth>();var wallet=EncoreEconomy.Active;
        if(collected || !hp || !wallet || string.IsNullOrWhiteSpace(wallet.walletKey))return;
        collected=true;wallet.Credit((kind+1)*100);
        if(kind<2)hp.Heal(1);
        else if(powerEffect)powerEffect.SendMessage("OnTriggerEnter2D",other);
        gameObject.SetActive(false);
    }
}
