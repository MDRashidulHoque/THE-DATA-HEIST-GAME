using UnityEngine;
using UnityEngine.SceneManagement;

public static class HeistArcadeSupplies
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Listen(){SceneManager.sceneLoaded-=Restore;SceneManager.sceneLoaded+=Restore;}
    static void Restore(Scene scene, LoadSceneMode mode){
        if(scene.name!="Level3" && scene.name!="Level4")return;
        var root=GameObject.Find("Encore reward stations");if(!root)return;
        string[] keys={"Soda","Protein","Cell"};
        foreach(Transform t in root.transform){
            for(int i=0;i<keys.Length;i++){
                if(t.name!="Encore "+keys[i])continue;
                var pickup=t.GetComponent<EncorePickup>();if(!pickup)pickup=t.gameObject.AddComponent<EncorePickup>();
                pickup.kind=i;var effect=t.Find("Power Cell effect");if(effect)pickup.powerEffect=effect.gameObject;
                var child=t.Find(keys[i]);if(child){var art=child.GetComponent<SpriteRenderer>();
                    if(art && !art.sprite)art.sprite=EncoreCast.Picture("Encore/"+keys[i]);}
            }
        }
    }
}
