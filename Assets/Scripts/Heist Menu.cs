using UnityEngine;
using UnityEngine.SceneManagement;

public class HeistMenu : MonoBehaviour
{
    public GameObject gamePanel;
    public GameObject shopPanel;
    public GameObject optionsPanel;
    public RunnerPrototype runner;

    void Start()
    {
        Back();
    }

    void ShowPanel(GameObject selected)
    {
        gamePanel.SetActive(selected == gamePanel);
        shopPanel.SetActive(selected == shopPanel);
        optionsPanel.SetActive(selected == optionsPanel);
    }

    public void Play()
    {
        runner.StopRun();
        SceneManager.LoadScene("Game");
    }

    public void Shop()
    {
        runner.StopRun();
        ShowPanel(shopPanel);
    }

    public void Options()
    {
        runner.StopRun();
        ShowPanel(optionsPanel);
    }

    public void Back()
    {
        runner.StopRun();
        ShowPanel(null);
    }

    public void SetVolume(float value)
    {
        AudioListener.volume = value;
    }

    public void Quit()
    {
        Debug.Log("Quit pressed");
        Application.Quit();
    }
}
