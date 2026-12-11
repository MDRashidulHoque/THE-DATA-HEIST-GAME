using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using DataHeist.Rooftops;

public static class CampaignInstall
{
    static string folder;
    static Dictionary<string,Sprite> art=new Dictionary<string,Sprite>();
    [MenuItem("Tools/The Data Heist/Install Lake Highway campaign")]
    static void Install()
    {
        if(Application.isPlaying)return;
        var active=SceneManager.GetActiveScene();
        if(active.name!="Level2"){Notice("Open your working Level2 scene in Edit Mode first.");return;}
        var highway=GameObject.Find("Level2 - Night Market/12 roof route");
        var army=GameObject.Find("Fresh Level2 enemies");
        var supplies=GameObject.Find("Visible rooftop supplies");
        var finish=Object.FindFirstObjectByType<HeistFinish>();
        if(!highway || !army || !supplies || !finish || !finish.winPanel || !supplies.GetComponentInChildren<HeistFood>()){
            Notice("Level2 needs the working 12 roofs, Fresh Level2 enemies, Visible rooftop supplies and the finish panel. No changes made.");return;
        }
        var dir=Path.GetDirectoryName(active.path).Replace('\\','/');
        var game=dir+"/Game.unity";var two=active.path;var three=dir+"/Level3.unity";
        if(!File.Exists(game)||File.Exists(three)){Notice("Need Game.unity beside Level2. An existing Level3.unity is never overwritten.");return;}
        string[] scripts=AssetDatabase.FindAssets("CampaignInstall t:MonoScript");
        foreach(var id in scripts){var path=AssetDatabase.GUIDToAssetPath(id);if(path.EndsWith("/Editor/CampaignInstall.cs"))folder=path.Substring(0,path.Length-"/Editor/CampaignInstall.cs".Length);}
        if(folder==null)return;
        foreach(var key in new[]{"Lake","Bike","Bot","Drone","Soda","Protein","Barrier","Cell","Wallet","Vitals","Complete"}){
            var p=folder+"/Art/"+key+".png";var imp=AssetImporter.GetAtPath(p) as TextureImporter;
            if(!imp){Notice("Missing art: "+key);return;}
            imp.textureType=TextureImporterType.Sprite;imp.spriteImportMode=SpriteImportMode.Single;
            imp.alphaIsTransparency=true;imp.SaveAndReimport();art[key]=AssetDatabase.LoadAssetAtPath<Sprite>(p);
        }
        if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
        // Keep the original scenes for an easy rollback outside the build list.
        string backup=AssetDatabase.GenerateUniqueAssetPath(dir+"/CampaignBackup");AssetDatabase.CreateFolder(dir,Path.GetFileName(backup));
        if(!AssetDatabase.CopyAsset(two,backup+"/OriginalLevel2.unity") || !AssetDatabase.CopyAsset(game,backup+"/OriginalGame.unity") ||
           !EditorSceneManager.SaveScene(active,three,true)){Notice("Could not create scene copies. Stopped.");return;}
        var s=EditorSceneManager.OpenScene(three);
        MakeRoad();Screen("");Music("LakesideDrive");EditorSceneManager.SaveScene(s);
        s=EditorSceneManager.OpenScene(two);Screen("Level3");Music("RelayRush");EditorSceneManager.SaveScene(s);
        s=EditorSceneManager.OpenScene(game);Screen("Level2");EditorSceneManager.SaveScene(s);
        var list=new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
        foreach(string p in new[]{game,two,three}){
            int at=list.FindIndex(delegate(EditorBuildSettingsScene entry){return entry.path==p;});
            if(at<0)list.Add(new EditorBuildSettingsScene(p,true));else list[at]=new EditorBuildSettingsScene(p,true);
        }
        EditorBuildSettings.scenes=list.ToArray();AssetDatabase.SaveAssets();
        Notice("Game, Level2 and Level3 are ready. Test from Game. If your active profile overrides the shared scene list, enable all three in that profile too.");
    }
    static void MakeRoad(){
        var route=GameObject.Find("Level2 - Night Market/12 roof route").transform;
        var army=GameObject.Find("Fresh Level2 enemies").transform;
        var supplies=GameObject.Find("Visible rooftop supplies");
        var wire=supplies.GetComponentInChildren<HeistFood>().gameObject;
        NeonRoofDevice battery=null;
        foreach(var d in supplies.GetComponentsInChildren<NeonRoofDevice>())if(d.kind==NeonRoofDevice.Device.Battery)battery=d;
        var fresh=new GameObject("Lake Highway supplies");
        Object.FindFirstObjectByType<HeistHealth>().gameObject.AddComponent<PowerCellVolley>().bolt=art["Cell"];
        for(int i=0;i<12;i++){
            var r=route.Find("Roof "+(i+1).ToString("00"));var slab=r.Find("Solid roof");var b=slab.GetComponent<BoxCollider2D>().bounds;
            var sky=r.Find("Night sky").GetComponent<SpriteRenderer>(); sky.sprite=art["Lake"];
            sky.transform.localScale=new Vector3(34.1f/sky.sprite.bounds.size.x,20/sky.sprite.bounds.size.y,1);
            sky.color=Color.white;sky.flipX=i%2==1;
            float mid=b.center.x;
            // Join the rooftops into asphalt and remove building windows.
            slab.localScale=new Vector3(slab.localScale.x*34.05f/b.size.x,slab.localScale.y,1);
            slab.GetComponent<SpriteRenderer>().color=new Color(.075f,.09f,.15f);
            foreach(Transform t in r)if(t.name=="Window")t.gameObject.SetActive(false);
            for(int k=-2;k<=2;k++){
                var stripe=Object.Instantiate(r.Find("Cyan edge").gameObject,r);stripe.name="Road marking";
                stripe.transform.position=new Vector3(mid+k*6,b.max.y-.72f,0);
                var sc=stripe.transform.localScale;sc.x*=.10f;stripe.transform.localScale=sc;
                stripe.GetComponent<SpriteRenderer>().color=new Color(.93f,.79f,.52f);
            }
            bool cell=i%3==2 && battery;
            var source=cell?battery.gameObject:wire;
            var obj=Object.Instantiate(source,fresh.transform,true);obj.name=source.name;
            obj.SetActive(true);var c=obj.GetComponentInChildren<Collider2D>();Physics2D.SyncTransforms();
            obj.transform.position+=new Vector3(b.min.x+4,b.max.y+.85f,0)-c.bounds.center;
            Paint(obj,cell?"Cell":i%3==0?"Soda":"Protein",1.15f);
            if(i%3==1 || i==11){
                var barrier=new GameObject("Road barricade - jump");barrier.transform.SetParent(r,false);
                barrier.transform.position=new Vector3(mid+7,b.max.y+.63f,0);
                var box=barrier.AddComponent<BoxCollider2D>();box.size=new Vector2(1.4f,1.15f);box.isTrigger=true;
                barrier.AddComponent<HighwayBarrier>();Paint(barrier,"Barrier",1.4f);
            }
        }
        supplies.SetActive(false);
        foreach(Transform enemy in army){
            var device=enemy.GetComponent<NeonRoofDevice>();bool turret=device && device.kind==NeonRoofDevice.Device.Turret;
            if(turret && !(enemy.name.StartsWith("Roof 10 ")||enemy.name.StartsWith("Roof 11 ")||enemy.name.StartsWith("Roof 12 "))){
                enemy.gameObject.SetActive(false);continue;
            }
            string key=turret?"Bot":device?"Drone":"Bike";Paint(enemy.gameObject,key,key=="Drone"?1.3f:1.65f);
            if(turret)device.art=enemy.Find("Highway artwork").GetComponent<SpriteRenderer>();
            var mark=enemy.GetComponent<HeistEnemy>();if(!mark){mark=enemy.gameObject.AddComponent<HeistEnemy>();mark.enabled=false;}
            int layer=LayerMask.NameToLayer("Enemy");if(layer>=0)enemy.gameObject.layer=layer;
            enemy.name=key+" - "+enemy.name;
        }
    }
    static void Paint(GameObject obj,string key,float height){
        int visualLayer=0, sorting=0;
        foreach(var r in obj.GetComponentsInChildren<SpriteRenderer>(true)){
            if(r.enabled){visualLayer=r.gameObject.layer;sorting=r.sortingLayerID;}r.enabled=false;
        }
        var go=new GameObject("Highway artwork");go.layer=visualLayer;go.transform.SetParent(obj.transform,false);
        var box=obj.GetComponentInChildren<Collider2D>();if(box)go.transform.position=box.bounds.center;
        var sr=go.AddComponent<SpriteRenderer>();sr.sprite=art[key];sr.sortingLayerID=sorting;sr.sortingOrder=150;
        var s=obj.transform.lossyScale;float k=height/sr.sprite.bounds.size.y;
        go.transform.localScale=new Vector3(k/Mathf.Abs(s.x),k/Mathf.Abs(s.y),1);
    }
    static void Music(string clip){var m=new GameObject("Campaign soundtrack").AddComponent<CampaignMusic>();m.clip=AssetDatabase.LoadAssetAtPath<AudioClip>(folder+"/Resources/"+clip+".wav");}
    static Image ImageAt(Transform p,string name,string key,Vector2 anchor,Vector2 size){
        var o=new GameObject(name,typeof(RectTransform),typeof(Image));o.transform.SetParent(p,false);
        var im=o.GetComponent<Image>();im.sprite=art[key];im.raycastTarget=false;
        im.rectTransform.anchorMin=im.rectTransform.anchorMax=anchor;im.rectTransform.sizeDelta=size;return im;
    }
    static void Screen(string dest){
        var f=Object.FindFirstObjectByType<HeistFinish>();if(!f || !f.winPanel)throw new System.InvalidOperationException("HeistFinish needs Win Panel in "+SceneManager.GetActiveScene().name);
        var panel=f.winPanel.transform;
        foreach(var t in panel.GetComponentsInChildren<TMP_Text>(true))if(t.text.Trim().ToUpperInvariant()=="HEIST COMPLETE")t.gameObject.SetActive(false);
        var banner=ImageAt(panel,"Extraction banner","Complete",new Vector2(.5f,.72f),new Vector2(600,168));banner.preserveAspect=true;
        if(dest!=""){
            var old=panel.Find("Next rooftop");if(old)Object.DestroyImmediate(old.gameObject);
            var im=ImageAt(panel,"Next rooftop","Vitals",new Vector2(.5f,.25f),new Vector2(260,62));im.raycastTarget=true;
            var button=im.gameObject.AddComponent<Button>();button.targetGraphic=im;
            var link=im.gameObject.AddComponent<CampaignNext>();link.destination=dest;UnityEventTools.AddPersistentListener(button.onClick,link.Go);
            var text=new GameObject("Label",typeof(RectTransform),typeof(TextMeshProUGUI)).GetComponent<TextMeshProUGUI>();
            text.transform.SetParent(im.transform,false);text.rectTransform.anchorMin=Vector2.zero;text.rectTransform.anchorMax=Vector2.one;
            text.rectTransform.offsetMin=text.rectTransform.offsetMax=Vector2.zero;text.text=dest=="Level2"?"LEVEL 2  >":"LEVEL 3  >";text.fontSize=30;text.alignment=TextAlignmentOptions.Center;text.raycastTarget=false;
        }
        foreach(var t in Object.FindObjectsByType<TMP_Text>(FindObjectsInactive.Include,FindObjectsSortMode.None)){
            if(!t.GetComponentInParent<Canvas>(true)||t.transform.IsChildOf(panel))continue;
            string n=(t.name+" "+t.text).ToLowerInvariant();bool hp=n.Contains("health");
            if(!hp&&!n.Contains("balance")&&!n.Contains("money")&&!n.Contains("$"))continue;
            var rt=t.rectTransform;var im=ImageAt(rt.parent,"Campaign HUD plate",hp?"Vitals":"Wallet",rt.anchorMin,rt.sizeDelta+new Vector2(16,6));
            im.rectTransform.anchorMax=rt.anchorMax;im.rectTransform.pivot=rt.pivot;im.rectTransform.anchoredPosition=rt.anchoredPosition;im.transform.SetSiblingIndex(rt.GetSiblingIndex());im.gameObject.AddComponent<LayoutElement>().ignoreLayout=true;
        }
    }
    static void Notice(string m){EditorUtility.DisplayDialog("Midnight Lake Highway",m,"OK");}
}
