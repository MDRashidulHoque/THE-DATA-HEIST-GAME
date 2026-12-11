using UnityEngine;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(BoxCollider2D))]
public class HeistFinish : MonoBehaviour
{
    public GameObject winPanel;

    private bool completed;

    void Awake()
    {
        // Let the player pass through the finish point
        GetComponent<BoxCollider2D>().isTrigger = true;

        // Hide the win screen at the start
        if (winPanel != null)
            winPanel.SetActive(false);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        // Do not finish the same level twice
        if (completed)
            return;

        // Only the player can finish the level
        if (other.GetComponentInParent<HeistHealth>() == null)
            return;

        completed = true;

        // Show the win screen
        if (winPanel != null)
            winPanel.SetActive(true);

        // Pause the gameplay
        Time.timeScale = 0f;
    }

    public void PlayAgain()
    {
        // Bring the game speed back to normal
        Time.timeScale = 1f;

        // Start this level again
        SceneManager.LoadScene(
            SceneManager.GetActiveScene().buildIndex
        );
    }

    public void MainMenu()
    {
        // Restore time before opening the menu
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }

    void OnDisable()
    {
        // Do not leave the game paused when this object turns off
        if (completed)
            Time.timeScale = 1f;
    }
}