using UnityEngine;
using UnityEngine.SceneManagement;

[DefaultExecutionOrder(21000)]
public class StageAvatar : MonoBehaviour
{
    Rigidbody2D body; SpriteRenderer art; Sprite[] poses;
    float nextShot, kissUntil, height;
    Collider2D feet; SpriteRenderer[] previous;
    void Start(){
        body=GetComponentInParent<Rigidbody2D>();
        if(!body)body=GetComponentInChildren<Rigidbody2D>();
        if(!body){Debug.LogWarning("Heist: selected player has no Rigidbody2D");enabled=false;return;}
        var old=GetComponent<EncoreRunner>();if(old)old.enabled=false;
        previous=body.GetComponentsInChildren<SpriteRenderer>(true);
        SpriteRenderer original=null;
        foreach(var r in previous)if(r && r.sprite && (!original || r.bounds.size.y>original.bounds.size.y))original=r;
        feet=body.GetComponent<Collider2D>();if(!feet)feet=body.GetComponentInChildren<Collider2D>();
        poses=new Sprite[5];string[] names={"Run","Jump","Crouch","Kiss","Heart"};
        for(int i=0;i<5;i++){poses[i]=StageArt.Get(names[i]);if(!poses[i]){enabled=false;return;}}
        int cast=Mathf.Clamp(PlayerPrefs.GetInt("Encore.Cast",0),0,3);
        if(cast!=0){
            if(cast==3)for(int i=0;i<4;i++)poses[i]=StageArt.Get(i==3?"Front3":"Move3");
            if(cast==1 || cast==2){for(int i=0;i<4;i++)poses[i]=StageArt.Get(cast==1?"Cena":"Dora");}
            poses[4]=StageArt.Get(EncoreCast.Shots[cast]);
        }
        height=Mathf.Max(1.8f,feet?feet.bounds.size.y:original?original.bounds.size.y:2.4f);
        for(int i=0;i<poses.Length;i++){if(!poses[i]){Debug.LogError("Heist: missing pose "+i+" for "+EncoreCast.Names[cast]);enabled=false;return;}}
        var child=new GameObject(EncoreCast.Names[cast]+" visual");child.layer=body.gameObject.layer;child.transform.SetParent(transform,false);
        art=child.AddComponent<SpriteRenderer>();art.flipX=cast==2;if(original)art.sortingLayerID=original.sortingLayerID;art.sortingOrder=original?original.sortingOrder+2:20;
        foreach(var r in previous)if(r)r.forceRenderingOff=true;var attack=body.GetComponent("HeistCharacterAttack") as Behaviour;if(attack)attack.enabled=false;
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
        var box=feet;
        if(box){var foot=box.bounds.min.y; art.transform.position+=Vector3.up*(foot-art.bounds.min.y);}
    }
}
