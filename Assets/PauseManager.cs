using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseManager : MonoBehaviour
{
    public GameObject pauseMenu;

    public void PauseGame()
    {
        Time.timeScale = 0f; // 🔥 freezes game
        pauseMenu.SetActive(true);
    }

    public void ResumeGame()
    {
        Time.timeScale = 1f; // 🔥 resumes game
        pauseMenu.SetActive(false);
    }

    public void QuitToMenu()
    {
        Time.timeScale = 1f; // IMPORTANT reset
        SceneManager.LoadScene("MainMenu"); // your scene name
    }
}
