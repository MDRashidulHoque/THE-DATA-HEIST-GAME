using UnityEngine;
using UnityEngine.SceneManagement;

public class HeistLevelButtons : MonoBehaviour
{
    public void RetryLevel()
    {
        // Unpause and restart the current level.
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void BackToMainMenu()
    {
        // Unpause and return to the main menu.
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }
}