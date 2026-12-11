using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;
using DataHeist.Rooftops;

public static class Level2FinalPass
{
    [MenuItem("Tools/The Data Heist/Fill Level2 rooftops")]
    static void Apply()
    {
        var route = GameObject.Find("Level2 - Night Market/12 roof route");
        var scene = SceneManager.GetActiveScene();
        var finish = Object.FindFirstObjectByType<HeistFinish>();
        if (Application.isPlaying || scene.name != "Level2" || !route || !finish || !finish.winPanel ||
            !route.transform.Find("Rewards updated") || route.transform.Find("Final encounters ready"))
        { Say("Open Level2 in Edit Mode after applying Enemy Mix and Rewards. Run only once."); return; }

        GameObject guard=null, scanner=null, turret=null, rice=null, mochi=null, battery=null;
        var roofs=new Transform[12];
        for(int i=0;i<12;i++){
            roofs[i]=route.transform.Find("Roof "+(i+1).ToString("00"));
            if(!roofs[i] || !roofs[i].Find("Solid roof") || !roofs[i].Find("Night sky") || !roofs[i].Find("Encounter"))
            {Say("A roof or encounter is missing. Nothing changed.");return;}
            foreach(Transform t in roofs[i].Find("Encounter")){
                if(!t.gameObject.activeSelf)continue;
                var device=t.GetComponent<NeonRoofDevice>();
                if(device){
                    if(device.kind==NeonRoofDevice.Device.Scanner)scanner=t.gameObject;
                    if(device.kind==NeonRoofDevice.Device.Turret)turret=t.gameObject;
                    if(device.kind==NeonRoofDevice.Device.Battery)battery=t.gameObject;
                }else if(t.GetComponent<HeistEnemy>())guard=t.gameObject;
                else if(t.GetComponent<HeistFood>())rice=t.gameObject;
                else if(t.Find("Mochi picture") && t.Find("Mochi picture").GetComponent<SpriteRenderer>().enabled)mochi=t.gameObject;
            }
        }
        if(!guard || !scanner || !turret || !rice || !mochi || !battery){Say("A working enemy or reward template is missing. Nothing changed.");return;}
        Undo.IncrementCurrentGroup();int group=Undo.GetCurrentGroup();
        int pickups=0;
        for(int i=0;i<12;i++){
            var roof=roofs[i];
            var floor=roof.Find("Solid roof").GetComponent<BoxCollider2D>().bounds;
            var old=roof.Find("Encounter").gameObject;
            var row=new GameObject("Final encounter");
            Undo.RegisterCreatedObjectUndo(row,"Populate roof");row.transform.SetParent(roof,false);
            // A free starting roof, then four or five threats with space at both edges.
            int threats=i==0?0:(i%2==1?4:5);
            for(int j=0;j<threats;j++){
                int type=(i+j+1)%3;
                var source=type==0?guard:type==1?scanner:turret;
                var pos=new Vector3(floor.min.x+4+j*(floor.size.x-8)/(threats-1),floor.max.y+(type==1?2.4f:.82f),0);
                var e=Copy(source,row.transform,pos);
                if(type==2){
                    var art=e.GetComponent<SpriteRenderer>();
                    if(art){art.enabled=true;art.sortingOrder=18;}
                }
            }
            int count=i==0 || i==4 || i==8 ? 1:2;
            for(int j=0;j<count;j++){
                int kind=pickups++%3;
                var pos=new Vector3(floor.min.x+(j==0?2.2f:floor.size.x-3),floor.max.y+.9f,0);
                var source=kind==0?rice:kind==1?mochi:battery;
                Copy(source,row.transform,pos);
                if(kind==1){
                    // Two old $100 disk credits give one visible $200 Mochi.
                    var bonus=Copy(mochi,row.transform,pos);
                    foreach(var sr in bonus.GetComponentsInChildren<SpriteRenderer>())sr.enabled=false;
                }
            }
            Undo.RecordObject(old,"Hide previous mix");old.SetActive(false);
            var sky=roof.Find("Night sky");Undo.RecordObject(sky,"Lower skyline");sky.position+=Vector3.down*1.2f;
        }
        var panel=finish.winPanel.transform;
        var bg=Plate(panel,"Extraction skyline",new Color(.38f,.48f,.68f,1f));
        bg.sprite=roofs[0].Find("Night sky").GetComponent<SpriteRenderer>().sprite;
        bg.transform.SetAsFirstSibling();
        foreach(var label in Object.FindObjectsByType<TMP_Text>(FindObjectsInactive.Include,FindObjectsSortMode.None)){
            if(label.gameObject.scene!=scene || !label.GetComponentInParent<Canvas>(true) || label.transform.IsChildOf(panel))continue;
            string key=(label.name+" "+label.text).ToLowerInvariant();
            bool hp=key.Contains("health");
            if(!hp && !key.Contains("money") && !key.Contains("balance") && !key.Contains("$"))continue;
            Undo.RecordObject(label,"Color HUD");
            label.color=hp?new Color(.45f,1,.8f):new Color(1,.84f,.4f);
            label.fontStyle |= FontStyles.Bold;
            // Place the dark plate beside the label in draw order, behind the text.
            var plate=Plate(label.transform.parent,"HUD plate",new Color(.025f,.04f,.12f,.84f));
            var rt=plate.rectTransform;var src=label.rectTransform;
            rt.anchorMin=src.anchorMin;rt.anchorMax=src.anchorMax;rt.pivot=src.pivot;
            rt.sizeDelta=src.sizeDelta+new Vector2(10,4);rt.anchoredPosition=src.anchoredPosition;
            plate.gameObject.AddComponent<LayoutElement>().ignoreLayout=true;
            rt.SetSiblingIndex(src.GetSiblingIndex());
        }
        var marker=new GameObject("Final encounters ready");Undo.RegisterCreatedObjectUndo(marker,"Mark applied");marker.transform.SetParent(route.transform,false);
        Undo.CollapseUndoOperations(group);EditorSceneManager.MarkSceneDirty(scene);Say("12 roofs ready. Save Level2 and play.");
    }

    static GameObject Copy(GameObject src,Transform parent,Vector3 point){
        var go=Object.Instantiate(src,parent,true);go.name=src.name;go.SetActive(true);
        Physics2D.SyncTransforms();var box=go.GetComponentInChildren<Collider2D>();
        go.transform.position+=point-(box?box.bounds.center:go.transform.position);return go;
    }
    static Image Plate(Transform parent,string title,Color tint){
        var go=new GameObject(title,typeof(RectTransform),typeof(Image));
        Undo.RegisterCreatedObjectUndo(go,title);go.transform.SetParent(parent,false);
        var image=go.GetComponent<Image>();image.raycastTarget=false;image.color=tint;
        var rt=image.rectTransform;rt.anchorMin=Vector2.zero;rt.anchorMax=Vector2.one;rt.offsetMin=rt.offsetMax=Vector2.zero;return image;
    }
    static void Say(string message){EditorUtility.DisplayDialog("Level 2",message,"OK");}
}
