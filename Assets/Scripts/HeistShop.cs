using UnityEngine;
using UnityEngine.SceneManagement;

public class HeistShop : MonoBehaviour
{
    public const string CharacterKey = "HeistCharacter";

    [SerializeField] private GameObject shopPanel;
    [SerializeField] private GameObject mainMenuPanel;
    [SerializeField] private string gameSceneName = "Game";

    private bool loading;

    private void Start()
    {
        BackToMenu();
    }

    public void OpenShop()
    {
        if (shopPanel == null)
        {
            Debug.LogError("Assign Shop Panel in the Heist Shop Inspector.", this);
            return;
        }

        if (mainMenuPanel != null)
            mainMenuPanel.SetActive(false);

        shopPanel.SetActive(true);
    }

    public void BackToMenu()
    {
        // Close the shop and show the main menu again.
        if (shopPanel != null)
            shopPanel.SetActive(false);

        if (mainMenuPanel != null)
            mainMenuPanel.SetActive(true);
    }

    public void SelectRunner()
    {
        StartGameAs(0);
    }

    public void SelectNinja()
    {
        StartGameAs(1);
    }

    public void SelectSwagGirl()
    {
        StartGameAs(2);
    }

    private void StartGameAs(int characterId)
    {
        if (loading)
            return;

        if (!Application.CanStreamedLevelBeLoaded(gameSceneName))
        {
            Debug.LogError("Add this scene to the build scene list: " + gameSceneName, this);
            return;
        }

        // Save the character before opening the gameplay scene.
        loading = true;
        PlayerPrefs.SetInt(CharacterKey, characterId);
        PlayerPrefs.Save();

        Time.timeScale = 1f;
        SceneManager.LoadScene(gameSceneName);
    }
}