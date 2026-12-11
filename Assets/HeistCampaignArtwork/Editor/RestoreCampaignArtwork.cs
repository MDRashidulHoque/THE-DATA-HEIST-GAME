using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class RestoreCampaignArtwork
{
    [MenuItem("The Data Heist/Restore Level 2 or 3 Artwork")]
    static void Apply()
    {
        var scene=SceneManager.GetActiveScene();
        var route=GameObject.Find("Level2 - Night Market/12 roof route");
        if(Application.isPlaying || (scene.name!="Level2" && scene.name!="Level3") || !route){
            EditorUtility.DisplayDialog("Roof art","Open Level2 or Level3 in Edit Mode. The 12 roof route must be active.","OK");return;
        }
        var tile=Load("Tile");var sky=Load(scene.name=="Level3"?"Lake":"Sky");
        if(!tile || !sky){Debug.LogError("Place HeistCampaignArtwork directly inside Assets.");return;}
        int count=0;
        foreach(var sr in route.GetComponentsInChildren<SpriteRenderer>(true)){
            string n=sr.name;
            if(n!="Night sky" && n!="Solid roof" && n!="Cyan edge" && n!="Window" && n!="Road marking")continue;
            Undo.RecordObject(sr,"Restore rooftop sprite");
            var replacement=n=="Night sky"?sky:tile;
            // Preserve the existing world size, even if the restored texture uses a different PPU.
            var old=sr.sprite;
            if(n!="Solid roof"){
                var size=n=="Night sky"?new Vector2(34.1f,20):n=="Road marking"?new Vector2(2.9f,.16f):n=="Cyan edge"?new Vector2(29,.16f):new Vector2(.68f,1.05f);
                if(!old){Undo.RecordObject(sr.transform,"Fit artwork");
                    sr.transform.localScale=new Vector3(size.x/replacement.bounds.size.x,size.y/replacement.bounds.size.y,1);}
            }else if(!old){
                var box=sr.GetComponent<BoxCollider2D>();
                if(sr.transform.Find("Restored facade"))continue;
                if(box && Mathf.Abs(box.size.x-tile.bounds.size.x)>.0001f){
                    // Put a correctly sized visual on a child, leaving the collider untouched.
                    var child=new GameObject("Restored facade");Undo.RegisterCreatedObjectUndo(child,"Restore facade");
                    child.transform.SetParent(sr.transform,false);child.transform.localPosition=box.offset;
                    child.transform.localScale=new Vector3(box.size.x/tile.bounds.size.x,box.size.y/tile.bounds.size.y,1);
                    var art=child.AddComponent<SpriteRenderer>();art.sprite=tile;art.color=sr.color;art.sortingOrder=-8;
                    count++;continue;
                }
            }
            sr.sprite=replacement;sr.enabled=true;count++;
        }
        EditorSceneManager.MarkSceneDirty(scene);
        EditorUtility.DisplayDialog("Roof art","Restored "+count+" roof, sky and window renderers. Save this scene and test.","OK");
    }

    static Sprite Load(string name){
        var path="Assets/HeistCampaignArtwork/Art/"+name+".png";
        var t=AssetImporter.GetAtPath(path) as TextureImporter;if(!t)return null;
        t.textureType=TextureImporterType.Sprite;t.spriteImportMode=SpriteImportMode.Single;t.spritePixelsPerUnit=100;t.SaveAndReimport();
        return AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }
}
