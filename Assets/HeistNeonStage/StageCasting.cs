using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public static class StageCasting
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Boot(){SceneManager.sceneLoaded-=Enter;SceneManager.sceneLoaded+=Enter;}
    static void Enter(Scene scene,LoadSceneMode mode){
        if(scene.name!="Game" && scene.name!="Level2" && scene.name!="Level3" && scene.name!="Level4")return;
        if(PlayerPrefs.GetInt(EncoreChoice.Key)!=1)return;
        new GameObject("Heist casting").AddComponent<StagePlayerFinder>();
    }
}
