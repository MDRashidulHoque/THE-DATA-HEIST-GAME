using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using DataHeist.Rooftops;

public static class RestoreHeistGameplay
{
    [MenuItem("The Data Heist/Restore Level 2 or 3 Gameplay")]
    static void Apply(){
        var scene=SceneManager.GetActiveScene();bool lake=scene.name=="Level3";
        var route=GameObject.Find("Level2 - Night Market/12 roof route");
        var health=Object.FindFirstObjectByType<HeistHealth>();
        if(Application.isPlaying || (!lake && scene.name!="Level2") || !route || !health){
            Say("Open Level2 or Level3 in Edit Mode with the 12 roof route and Player.");return;}
        var floors=new Bounds[12];
        for(int i=0;i<12;i++){
            var roof=route.transform.Find("Roof "+(i+1).ToString("00")+"/Solid roof");
            var c=roof?roof.GetComponent<BoxCollider2D>():null;
            if(!c || !c.enabled){Say("Missing a solid roof collider. No changes made.");return;}floors[i]=c.bounds;
        }
        string[] keys=lake?new[]{"Bot","Bike","Drone","Soda","Protein","Cell"}:new[]{"Turret","Sentry","Scanner","Onigiri","Mochi","Battery"};
        Sprite[] art=new Sprite[6];
        for(int i=0;i<6;i++){art[i]=Load(keys[i]);if(!art[i]){Say("Missing art: "+keys[i]);return;}}
        var tile=Load("Tile");if(!tile)return;
        var hero=health.GetComponentInChildren<SpriteRenderer>();
        var player=health.transform;
        int layer=LayerMask.NameToLayer("Enemy");
        if(layer<0){var old=Object.FindFirstObjectByType<HeistEnemy>();layer=old?old.gameObject.layer:0;}
        Undo.IncrementCurrentGroup();int undo=Undo.GetCurrentGroup();
        foreach(string name in new[]{"Fresh Level2 enemies","Visible rooftop supplies","Lake Highway supplies","Extra healing stops","Encore highway pickups","Encore reward stations","Heist restored gameplay"}){
            var old=GameObject.Find(name);if(old){Undo.RecordObject(old,"Hide previous group");old.SetActive(false);}
        }
        foreach(Transform r in route.transform)
            foreach(string name in new[]{"Final encounter","Encounter"}){
                var old=r.Find(name);if(old){Undo.RecordObject(old.gameObject,"Hide old encounter");old.gameObject.SetActive(false);}
            }
        var group=new GameObject("Heist restored gameplay");Undo.RegisterCreatedObjectUndo(group,"Restore gameplay");
        int index=0;
        for(int i=0;i<12;i++){
            var b=floors[i];int enemies=4;
            for(int j=0;j<enemies;j++){
                int type=(i+j+2)%3;
                var go=new GameObject("Roof "+(i+1)+" - "+keys[type]);go.transform.SetParent(group.transform);
                go.transform.position=new Vector3(Mathf.Lerp(b.min.x+5,b.max.x-5,(float)j/(enemies-1)),b.max.y+(type==2?2.35f:.85f),player.position.z);
                go.layer=layer;
                var sr=Picture(go,art[type],hero,type==2?1.3f:1.7f);
                var hit=go.AddComponent<BoxCollider2D>();hit.size=(Vector2)sr.bounds.size*.82f;hit.isTrigger=true;
                go.AddComponent<Rigidbody2D>().bodyType=RigidbodyType2D.Kinematic;
                go.AddComponent<HeistEnemy>().enabled=type==1;
                // Scanner floats; the turret flashes and shoots. Both can be hit.
                if(type!=1){
                    var d=go.AddComponent<NeonRoofDevice>();d.kind=type==0?NeonRoofDevice.Device.Turret:NeonRoofDevice.Device.Scanner;
                    d.art=sr;d.player=player;d.pulseSprite=tile;
                }
            }
            int slots=i==0||i==4||i==8?1:2;
            for(int j=0;j<slots;j++){
                int kind=index++%3;
                var go=new GameObject(keys[kind]+" - "+(i+1));go.transform.SetParent(group.transform);
                go.transform.position=new Vector3(b.min.x+b.size.x*(j==0?.18f:.83f),b.max.y+.75f,player.position.z);
                Picture(go,art[kind+3],hero,1.25f);
                var hit=go.AddComponent<CircleCollider2D>();hit.radius=.62f;hit.isTrigger=true;
                var food=go.AddComponent<HeistRestoredPickup>();food.heal=kind==0 || (lake && kind==1);
                food.reward=lake?(kind+1)*100:kind==0?50:kind==1?200:0;
                if(kind==2){
                    var effect=new GameObject("Battery effect");effect.transform.SetParent(go.transform,false);
                    effect.AddComponent<NeonRoofDevice>().kind=NeonRoofDevice.Device.Battery;food.powerEffect=effect;
                }
            }
        }
        Undo.CollapseUndoOperations(undo);EditorSceneManager.MarkSceneDirty(scene);
        Say("48 enemies and 21 pickups restored in "+scene.name+". Save and test Roof 2.");
    }
    static SpriteRenderer Picture(GameObject parent,Sprite art,SpriteRenderer hero,float height){
        var o=new GameObject("Artwork");o.transform.SetParent(parent.transform,false);o.layer=hero?hero.gameObject.layer:0;
        o.transform.localScale=Vector3.one*(height/art.bounds.size.y);
        var s=o.AddComponent<SpriteRenderer>();s.sprite=art;s.sortingOrder=240;
        if(hero)s.sortingLayerID=hero.sortingLayerID;return s;
    }
    static Sprite Load(string name){
        string p="Assets/HeistGameplay/Art/"+name+".png";
        var t=AssetImporter.GetAtPath(p) as TextureImporter;if(!t)return null;
        if(t.textureType!=TextureImporterType.Sprite || t.spriteImportMode!=SpriteImportMode.Single){
            t.textureType=TextureImporterType.Sprite;t.spriteImportMode=SpriteImportMode.Single;t.SaveAndReimport();}
        return AssetDatabase.LoadAssetAtPath<Sprite>(p);
    }
    static void Say(string text){EditorUtility.DisplayDialog("Heist Gameplay",text,"OK");}
}
