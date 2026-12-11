using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.IO;

public static class CornerInstall
{
    [MenuItem("Tools/The Data Heist/Apply corner HUD and new tracks")]
    static void Apply(){
        var active=SceneManager.GetActiveScene();
        if(Application.isPlaying || (active.name!="Game" && active.name!="Level2" && active.name!="Level3")){Debug.LogWarning("Open a gameplay scene in Edit Mode first.");return;}
        string initial=active.path; string dir=Path.GetDirectoryName(initial).Replace('\\','/');
        var names=new[]{"Game","Level2","Level3"};
        foreach(string n in names)if(!File.Exists(dir+"/"+n+".unity")){Debug.LogWarning("Missing scene: "+n);return;}
        var hp=Asset<Sprite>("Vitals");var cash=Asset<Sprite>("Wallet");
        var roof=Asset<AudioClip>("RelayLockdown");var lake=Asset<AudioClip>("Afterhours");
        if(!hp||!cash||!roof||!lake){Debug.LogWarning("Need the campaign Vitals/Wallet sprites and both CornerMix tracks.");return;}
        if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
        foreach(string n in names){
            var scene=EditorSceneManager.OpenScene(dir+"/"+n+".unity");
            var hud=Object.FindFirstObjectByType<CornerHud>();
            if(!hud)hud=new GameObject("Corner HUD").AddComponent<CornerHud>();
            hud.healthPlate=hp;hud.moneyPlate=cash;int count=hud.Arrange();
            if(n!="Game"){
                var music=Object.FindFirstObjectByType<CampaignMusic>();
                if(!music)music=new GameObject("Campaign soundtrack").AddComponent<CampaignMusic>();
                music.clip=n=="Level2"?roof:lake;
            }
            EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);
            Debug.Log(n+": arranged "+count+" counter labels.");
        }
        EditorSceneManager.OpenScene(initial);
        EditorUtility.DisplayDialog("Corner HUD","Updated Game, Level2 and Level3. Check Game view.","OK");
    }
    static T Asset<T>(string name) where T:Object{
        foreach(var id in AssetDatabase.FindAssets(name)){
            var p=AssetDatabase.GUIDToAssetPath(id);
            if(Path.GetFileNameWithoutExtension(p)==name){
                var a=AssetDatabase.LoadAssetAtPath<T>(p);if(a)return a;
            }
        }return null;
    }
}
