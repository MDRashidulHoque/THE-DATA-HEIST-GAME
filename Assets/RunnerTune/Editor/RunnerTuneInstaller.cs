using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.IO;
using System.Text.RegularExpressions;

public static class RunnerTuneInstaller
{
    [MenuItem("Tools/The Data Heist/Improve food lives jump and money")]
    static void Apply(){
        if(Application.isPlaying)return;
        var current=SceneManager.GetActiveScene();string original=current.path;
        if(current.name!="Level2" && current.name!="Level3"){Debug.LogWarning("Open Level2 or Level3 first.");return;}
        string dir=Path.GetDirectoryName(original);
        foreach(var n in new[]{"Level2","Level3"})if(!File.Exists(Path.Combine(dir,n+".unity")))return;
        if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
        string report="";
        foreach(string n in new[]{"Level2","Level3"}){
            var s=EditorSceneManager.OpenScene(Path.Combine(dir,n+".unity").Replace('\\','/'));
            var hp=Object.FindFirstObjectByType<HeistHealth>();
            var root=GameObject.Find(n=="Level2"?"Visible rooftop supplies":"Lake Highway supplies");
            if(!hp || !root){report+=n+": missing Player or working supplies; skipped.\n";continue;}
            var chip=Object.FindFirstObjectByType<LiveWalletChip>();
            if(!chip)chip=new GameObject("Wallet overlay",typeof(RectTransform)).AddComponent<LiveWalletChip>();
            chip.savedKey=WalletKey();
            var h=new SerializedObject(hp);var max=h.FindProperty("maxHealth");bool health=max!=null && max.propertyType==SerializedPropertyType.Integer;
            if(health){max.intValue=4;h.ApplyModifiedProperties();}
            string jump="";
            if(n=="Level2" && !GameObject.Find("Jump tuned +12 percent")){
                var runner=hp.GetComponent("HeistRunner");
                if(runner){var so=new SerializedObject(runner);var j=so.FindProperty("jumpSpeed");
                    if(j!=null && j.propertyType==SerializedPropertyType.Float){j.floatValue*=1.12f;so.ApplyModifiedProperties();new GameObject("Jump tuned +12 percent");jump=" Jump +12%.";}
                    else jump=" Jump Speed field not found.";}
            }
            var template=root.GetComponentInChildren<HeistFood>();
            var route=GameObject.Find("Level2 - Night Market/12 roof route");
            int added=0;
            if(template && route && !GameObject.Find("Extra healing stops")){
                var extras=new GameObject("Extra healing stops");
                for(int i=1;i<=12;i++){
                    var floor=route.transform.Find("Roof "+i.ToString("00")+"/Solid roof");if(!floor)continue;
                    var b=floor.GetComponent<BoxCollider2D>().bounds;
                    foreach(float fraction in new[]{.30f,.70f}){
                        var go=Object.Instantiate(template.gameObject,extras.transform,true);go.name=template.name;
                        var c=go.GetComponentInChildren<Collider2D>();Physics2D.SyncTransforms();
                        var pos=new Vector3(b.min.x+b.size.x*fraction,b.max.y+.72f,hp.transform.position.z);
                        go.transform.position+=pos-c.bounds.center;
                        Physics2D.SyncTransforms();
                        foreach(var sr in go.GetComponentsInChildren<SpriteRenderer>())if(sr.enabled){
                            sr.sortingOrder=240;sr.color=Color.white;
                            // Center child artwork on the actual pickup hitbox.
                            if(sr.transform!=go.transform)sr.transform.position+=pos-sr.bounds.center;
                        }
                        added++;
                    }
                }
            }
            EditorSceneManager.MarkSceneDirty(s);EditorSceneManager.SaveScene(s);
            report+=n+": "+added+" extra healing stops; "+(health?"max HP 4.":"maxHealth field missing.")+jump+"\n";
        }
        EditorSceneManager.OpenScene(original);EditorUtility.DisplayDialog("Runner tune",report,"OK");
    }
    static string WalletKey(){
        foreach(var id in AssetDatabase.FindAssets("HeistMoney t:MonoScript")){
            var path=AssetDatabase.GUIDToAssetPath(id);if(Path.GetFileName(path)!="HeistMoney.cs")continue;
            string code=File.ReadAllText(path);
            var matches=Regex.Matches(code,@"PlayerPrefs\s*\.\s*SetInt\s*\(\s*(""[^""]+""|\w+)\s*,");
            string result="";
            foreach(Match m in matches){
                string k=m.Groups[1].Value;
                if(k.StartsWith("\""))k=k.Trim('"');
                else {var decl=Regex.Match(code,@"\b"+Regex.Escape(k)+@"\s*=\s*""([^""]+)""");if(!decl.Success)return "";k=decl.Groups[1].Value;}
                if(result!="" && result!=k)return "";result=k;
            }
            return result;
        }return "";
    }
}
