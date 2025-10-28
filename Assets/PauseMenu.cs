using UnityEngine;

public class PauseMenu : MonoBehaviour
{
    public GameObject pauseMenuUI;
    public void ContinueGame()
    {
        pauseMenuUI.SetActive(false);
        Time.timeScale = 1f; // resume game time
    }
    public void ReplayGame()
    {
        // Assuming you have a scene manager to reload the current scene
        UnityEngine.SceneManagement.SceneManager.LoadScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex);
        Time.timeScale = 1f; // resume game time
    }
    public void Mainmenu()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("Home");
        Time.timeScale = 1f; // resume game time
    }
}
