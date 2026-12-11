using UnityEngine;

public class PowerCellVolley : MonoBehaviour
{
    public Sprite bolt;
    float next;
    void Update()
    {
        if(Time.timeScale==0 || DataHeist.Rooftops.NeonRoofDevice.StarCooldownMultiplier>=1 || Time.time<next)return;
#if ENABLE_INPUT_SYSTEM
        var kb=UnityEngine.InputSystem.Keyboard.current;
        bool fire=kb!=null && kb.fKey.isPressed;
#else
        bool fire=Input.GetKey(KeyCode.F);
#endif
        if(!fire)return;
        next=Time.time+.22f;
        var shot=new GameObject("Power Cell shot");shot.transform.position=transform.position+new Vector3(.6f,.1f,0);
        var sr=shot.AddComponent<SpriteRenderer>();sr.sprite=bolt;sr.sortingOrder=200;sr.color=new Color(1,.2f,.72f);
        shot.transform.localScale=new Vector3(.6f/bolt.bounds.size.x,.14f/bolt.bounds.size.y,1);
        shot.AddComponent<CellShot>();Destroy(shot,1.2f);
    }
}
