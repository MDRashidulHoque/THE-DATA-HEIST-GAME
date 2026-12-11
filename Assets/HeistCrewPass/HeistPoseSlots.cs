using UnityEngine;

[DefaultExecutionOrder(29000)]
public class HeistPoseSlots:MonoBehaviour
{
    Sprite[] optional=new Sprite[4]; StageAvatar actor; SpriteRenderer view; Rigidbody2D body; float next;
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Boot(){var g=new GameObject("Heist pose slots");DontDestroyOnLoad(g);g.AddComponent<HeistPoseSlots>();}
    void Start(){
        string[] keys={"CenaJump","CenaCrouch","DoraJump","DoraCrouch"};
        for(int i=0;i<4;i++){
            var t=Resources.Load<Texture2D>("CrewPassArt/"+keys[i]);
            if(t)optional[i]=Sprite.Create(t,new Rect(0,0,t.width,t.height),new Vector2(.5f,.5f),100,0,SpriteMeshType.FullRect);
        }
    }
    void LateUpdate(){
        int id=PlayerPrefs.GetInt("Encore.Cast");if(id!=1&&id!=2)return;
        if(!view){
            if(Time.unscaledTime<next)return;next=Time.unscaledTime+.25f;
            actor=Object.FindFirstObjectByType<StageAvatar>();if(!actor)return;
            var child=actor.transform.Find(EncoreCast.Names[id]+" visual");if(!child)return;
            view=child.GetComponent<SpriteRenderer>();body=actor.GetComponent<Rigidbody2D>();
        }
        if(!view||!body||!view.sprite||Time.timeScale==0)return;
        bool air=Mathf.Abs(body.linearVelocity.y)>.2f;
#if ENABLE_INPUT_SYSTEM
        var k=UnityEngine.InputSystem.Keyboard.current;
        bool low=k!=null && (k.sKey.isPressed||k.downArrowKey.isPressed);
#else
        bool low=Input.GetKey(KeyCode.S)||Input.GetKey(KeyCode.DownArrow);
#endif
        if(!air&&!low)return;
        var s=optional[(id-1)*2+(air?0:1)];if(!s || s==view.sprite)return;
        var old=view.bounds;view.sprite=s;view.transform.localScale*=old.size.y/Mathf.Max(.01f,view.bounds.size.y);
        view.transform.position+=Vector3.up*(old.min.y-view.bounds.min.y);
    }
}
