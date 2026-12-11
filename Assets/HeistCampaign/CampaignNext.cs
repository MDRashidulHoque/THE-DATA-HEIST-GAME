using UnityEngine;
using UnityEngine.SceneManagement;

public class CampaignNext : MonoBehaviour
{
    public string destination;
    public void Go()
    {
        if(!Application.CanStreamedLevelBeLoaded(destination)){
            Debug.LogError("Enable "+destination+" in the active Build Profile scene list.");return;
        }
        Time.timeScale=1;
        SceneManager.LoadScene(destination,LoadSceneMode.Single);
    }
}
