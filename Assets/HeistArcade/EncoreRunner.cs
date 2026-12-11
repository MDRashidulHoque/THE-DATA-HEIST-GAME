using UnityEngine;
using UnityEngine.SceneManagement;

public class EncoreRunner : MonoBehaviour
{
    Rigidbody2D body; SpriteRenderer art; Sprite[] poses;
    float nextShot, kissUntil, height;
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Listen(){SceneManager.sceneLoaded-=Enter;SceneManager.sceneLoaded+=Enter;}
    static void Enter(Scene scene,LoadSceneMode mode){
        if(scene.name!="Game" && scene.name!="Level2" && scene.name!="Level3" && scene.name!="Level4")return;
        if(PlayerPrefs.GetInt(EncoreChoice.Key)!=1)return;
        var hp=Object.FindFirstObjectByType<HeistHealth>();
        if(hp && !hp.GetComponent<EncoreRunner>())hp.gameObject.AddComponent<EncoreRunner>();
    }
    void Start(){
        body=GetComponent<Rigidbody2D>();
        var original=GetComponent<SpriteRenderer>();
        if(!body || !original){enabled=false;return;}
        poses=new Sprite[5];string[] names={"Run","Jump","Crouch","Kiss","Heart"};
        for(int i=0;i<5;i++){poses[i]=EncoreCast.Picture("Encore/"+names[i]);if(!poses[i]){enabled=false;return;}}
        int cast=Mathf.Clamp(PlayerPrefs.GetInt("Encore.Cast",0),0,3);
        if(cast!=0){
            for(int i=0;i<4;i++)poses[i]=EncoreCast.Art(i==3?"Front"+cast:"Move"+cast);
            if(cast==1 || cast==2){for(int i=0;i<4;i++)poses[i]=EncoreCast.Art(cast==1?"Cena":"Dora");}
            poses[4]=EncoreCast.Art(EncoreCast.Shots[cast]);
        }
        height=Mathf.Max(2.4f,original.bounds.size.y*1.85f);
        var child=new GameObject("Johnny Bravo");child.layer=original.gameObject.layer;child.transform.SetParent(transform,false);
        art=child.AddComponent<SpriteRenderer>();art.flipX=cast==2;art.sortingLayerID=original.sortingLayerID;art.sortingOrder=original.sortingOrder+1;
        original.forceRenderingOff=true;var attack=GetComponent("HeistCharacterAttack") as Behaviour;if(attack)attack.enabled=false;
        var volley=GetComponent("PowerCellVolley") as Behaviour;if(volley)volley.enabled=false;
    }
    void LateUpdate(){
        if(!art || Time.timeScale==0)return;
#if ENABLE_INPUT_SYSTEM
        var kb=UnityEngine.InputSystem.Keyboard.current;
        bool fire=kb!=null && kb.fKey.wasPressedThisFrame;
        bool down=kb!=null && (kb.sKey.isPressed || kb.downArrowKey.isPressed);
#else
        bool fire=Input.GetKeyDown(KeyCode.F);
        bool down=Input.GetKey(KeyCode.S)||Input.GetKey(KeyCode.DownArrow);
#endif
        if(fire && Time.time>=nextShot){
            nextShot=Time.time+.35f*1f;kissUntil=Time.time+.19f;
            var shot=new GameObject(EncoreCast.Shots[Mathf.Clamp(PlayerPrefs.GetInt("Encore.Cast"),0,3)]);shot.layer=art.gameObject.layer;
            shot.transform.position=transform.position+Vector3.right*.6f;
            var sr=shot.AddComponent<SpriteRenderer>();sr.sprite=poses[4];sr.sortingLayerID=art.sortingLayerID;sr.sortingOrder=art.sortingOrder+1;
            shot.transform.localScale=Vector3.one*(.65f/poses[4].bounds.size.x);
            shot.AddComponent<EncoreHeart>().speed=shot.name=="Shock"?29f:shot.name=="Bottle"?15f:19f;Destroy(shot,1.4f);
        }
        int pose=Time.time<kissUntil?3:Mathf.Abs(body.linearVelocity.y)>.2f?1:down?2:0;
        art.transform.localRotation=Quaternion.Euler(0,0,pose==3?-10f:pose==0?Mathf.Sin(Time.time*12f)*3f:0f);
        art.sprite=poses[pose];float k=height*(pose==2?.60f:1f)/art.sprite.bounds.size.y;
        var s=transform.lossyScale;art.transform.localScale=new Vector3(k/Mathf.Abs(s.x),k/Mathf.Abs(s.y),1);
        var box=GetComponent<Collider2D>();
        if(box){var foot=box.bounds.min.y; art.transform.position+=Vector3.up*(foot-art.bounds.min.y);}
    }
}
