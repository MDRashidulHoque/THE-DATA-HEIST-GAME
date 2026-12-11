using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using DataHeist.Rooftops;

public static class RebuildRoofEnemies
{
    static Sprite Load(string name)
    {
        string path = "Assets/FreshRoofEnemies/Art/" + name + ".png";
        var importer = AssetImporter.GetAtPath(path) as TextureImporter;
        if (!importer) return null;
        if (importer.textureType != TextureImporterType.Sprite || importer.spriteImportMode != SpriteImportMode.Single)
        {
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.SaveAndReimport();
        }
        return AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }

    [MenuItem("Tools/The Data Heist/Rebuild visible Level2 enemies")]
    static void Build()
    {
        var scene = SceneManager.GetActiveScene();
        if (Application.isPlaying || scene.name != "Level2") { Say("Open Level2 in Edit Mode."); return; }
        var floors = new List<BoxCollider2D>();
        HeistHealth player = null;
        foreach (var root in scene.GetRootGameObjects())
        {
            if (!root.activeInHierarchy) continue;
            if (!player) player = root.GetComponentInChildren<HeistHealth>();
            foreach (var floor in root.GetComponentsInChildren<BoxCollider2D>())
                if (floor.enabled && !floor.isTrigger && floor.name=="Solid roof") floors.Add(floor);
        }
        floors.Sort(CompareX);
        if (floors.Count != 12 || !player) { Say("Found "+floors.Count+" active Solid roof colliders. Need the 12-roof course and Player. Nothing changed."); return; }
        var sprites = new[]{Load("Turret"), Load("Sentry"), Load("Scanner")};
        var tile = Load("Tile");
        if (!sprites[0] || !sprites[1] || !sprites[2] || !tile) { Say("Keep FreshRoofEnemies directly inside Assets."); return; }
        var playerArt = player.GetComponentInChildren<SpriteRenderer>();
        int enemyLayer = LayerMask.NameToLayer("Enemy");
        if(enemyLayer<0) enemyLayer=0;
        Undo.IncrementCurrentGroup(); int group=Undo.GetCurrentGroup();
        var existing=GameObject.Find("Fresh Level2 enemies");
        if(existing) Undo.DestroyObjectImmediate(existing);
        // Hide only old enemies, leaving every pickup and floor alone.
        foreach(var floor in floors)
        {
            var roof=floor.transform.parent;
            foreach(var e in roof.GetComponentsInChildren<HeistEnemy>()) Hide(e.gameObject);
            foreach(var d in roof.GetComponentsInChildren<NeonRoofDevice>())
                if(d.kind==NeonRoofDevice.Device.Scanner || d.kind==NeonRoofDevice.Device.Turret) Hide(d.gameObject);
        }
        var holder=new GameObject("Fresh Level2 enemies");
        Undo.RegisterCreatedObjectUndo(holder,"Rebuild enemies");
        GameObject first=null;
        for(int i=1;i<12;i++)
        {
            var bounds=floors[i].bounds;
            int count=i%2==1?4:5;
            for(int j=0;j<count;j++)
            {
                int type=(i+j-1)%3;
                var go=new GameObject("Roof "+(i+1)+" - "+sprites[type].name);
                go.transform.SetParent(holder.transform);
                go.layer=type==0?0:enemyLayer;
                float height=type==2?1.25f:1.85f;
                go.transform.position=new Vector3(Mathf.Lerp(bounds.min.x+4,bounds.max.x-4,(float)j/(count-1)),bounds.max.y+(type==2?2.35f:height/2),player.transform.position.z);
                var art=new GameObject("Artwork"); art.transform.SetParent(go.transform,false);
                // Artwork uses the player's visible layer; physics stays on Enemy.
                art.layer=playerArt?playerArt.gameObject.layer:0;
                var sr=art.AddComponent<SpriteRenderer>(); sr.sprite=sprites[type];
                var shader=Shader.Find("Sprites/Default");
                if(shader) sr.sharedMaterial=AssetDatabase.GetBuiltinExtraResource<Material>("Sprites-Default.mat");
                if(playerArt) sr.sortingLayerID=playerArt.sortingLayerID;
                sr.sortingOrder=playerArt?Mathf.Clamp(playerArt.sortingOrder+100,100,32767):100;
                float scale=height/sr.sprite.bounds.size.y; art.transform.localScale=Vector3.one*scale;
                var box=go.AddComponent<BoxCollider2D>(); box.size=(Vector2)sr.sprite.bounds.size*scale*.8f; box.isTrigger=true;
                if(type!=0)
                {
                    var body=go.AddComponent<Rigidbody2D>();body.bodyType=RigidbodyType2D.Kinematic;
                    var target=go.AddComponent<HeistEnemy>();target.enabled=type==1;
                }
                if(type!=1)
                {
                    var d=go.AddComponent<NeonRoofDevice>(); d.kind=type==0?NeonRoofDevice.Device.Turret:NeonRoofDevice.Device.Scanner;
                    d.art=sr;d.player=player.transform;d.pulseSprite=tile;
                }
                if(!first)first=go;
            }
        }
        Undo.CollapseUndoOperations(group);EditorSceneManager.MarkSceneDirty(scene);
        Selection.activeGameObject=first;
        if(SceneView.lastActiveSceneView) SceneView.lastActiveSceneView.FrameSelected();
        Say("Created 49 enemies. The selected object is the first turret on Roof 2. Save Level2.");
    }
    static int CompareX(BoxCollider2D a,BoxCollider2D b){return a.bounds.center.x.CompareTo(b.bounds.center.x);}
    static void Hide(GameObject go){Undo.RecordObject(go,"Hide old enemy");go.SetActive(false);}
    static void Say(string s){EditorUtility.DisplayDialog("Fresh Level2 enemies",s,"OK");}
}
