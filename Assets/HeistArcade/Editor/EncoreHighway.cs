using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using DataHeist.Rooftops;

public static class EncoreHighway
{
    [MenuItem("Tools/The Data Heist/Midnight Encore Highway Pickups")]
    static void Install(){
        var scene=SceneManager.GetActiveScene();
        var route=GameObject.Find("Level2 - Night Market/12 roof route");
        var old=GameObject.Find("Encore highway pickups");if(!old)old=GameObject.Find("Lake Highway supplies");
        if(Application.isPlaying||scene.name!="Level3"||!route || !EncoreEconomy.Active){
            Debug.LogWarning("Open Level3 with the existing Lake Highway supplies active. Apply once.");return;
        }
        var hero=Object.FindFirstObjectByType<HeistHealth>();

        string[] keys={"Soda","Protein","Cell"};Sprite[] art=new Sprite[3];
        for(int i=0;i<3;i++){
            art[i]=EncoreCast.Picture("Encore/"+keys[i]);
            if(!art[i]){Debug.LogWarning("Install the shop card first to import the sprites.");return;}
        }
        var floors=new Bounds[12];
        for(int i=0;i<12;i++){
            var floor=route.transform.Find("Roof "+(i+1).ToString("00")+"/Solid roof");
            if(!floor||!hero){Debug.LogWarning("Missing working highway pickup or road.");return;}
            floors[i]=floor.GetComponent<BoxCollider2D>().bounds;
        }
        Undo.IncrementCurrentGroup();int group=Undo.GetCurrentGroup();
        var previous=GameObject.Find("Encore reward stations");if(previous)Undo.DestroyObjectImmediate(previous);
        var root=new GameObject("Encore reward stations");Undo.RegisterCreatedObjectUndo(root,"Place pickups");
        int index=0;
        for(int i=0;i<12;i++){
            int slots=i==0||i==4||i==8?1:2;
            for(int j=0;j<slots;j++){
                int kind=index++%3;
                var go=new GameObject("Encore "+keys[kind]);go.transform.SetParent(root.transform,false);
                var b=floors[i];var point=new Vector3(floors[0].min.x+13f+(index-1)*18.6f,b.max.y+.8f,hero.transform.position.z);
                go.transform.position=point;go.AddComponent<CircleCollider2D>().isTrigger=true;
                var payout=go.AddComponent<EncorePickup>();payout.kind=kind;
                if(kind==2){
                    var effect=new GameObject("Power Cell effect");effect.transform.SetParent(go.transform,false);
                    effect.AddComponent<NeonRoofDevice>().kind=NeonRoofDevice.Device.Battery;payout.powerEffect=effect;
                }
                int layer=0,sorting=0;
                var pic=new GameObject(keys[kind]);pic.layer=layer;pic.transform.SetParent(go.transform,false);pic.transform.position=point;
                var r=pic.AddComponent<SpriteRenderer>();r.sprite=art[kind];r.sortingLayerID=sorting;r.sortingOrder=245;
                var scale=go.transform.lossyScale;float k=1.15f/r.sprite.bounds.size.y;
                pic.transform.localScale=new Vector3(k/Mathf.Abs(scale.x),k/Mathf.Abs(scale.y),1);
            }
        }
        foreach(string name in new[]{"Lake Highway supplies","Extra healing stops","Encore highway pickups","Visible rooftop supplies"}){
            var g=GameObject.Find(name);if(g){Undo.RecordObject(g,"Replace old placements");g.SetActive(false);}
        }
        // Retire copied Level 2 healing pickups outside the known supply groups.
        foreach(var h in Object.FindObjectsByType<HeistFood>(FindObjectsSortMode.None)){
            if(h.gameObject.scene==scene){Undo.RecordObject(h.gameObject,"Retire old food");h.gameObject.SetActive(false);}
        }
        foreach(var h in Object.FindObjectsByType<MonoBehaviour>(FindObjectsSortMode.None)){
            if(h.GetType().Name=="RoofRice" && h.gameObject.scene==scene){Undo.RecordObject(h.gameObject,"Retire rooftop rice");h.gameObject.SetActive(false);}
        }
        Undo.CollapseUndoOperations(group);EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);
        Debug.Log("Midnight Lake Highway: 7 Neon Soda, 7 Neon Protein Bars, 7 Magenta Power Cells.");
    }
}
