using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
public class PauseMenu : MonoBehaviour
{
    
    public GameObject pausePanel;

    public static bool paused {get; private set;}
    
    // initially hide the menu
    void Awake()
    {
        paused = false;
        Time.timeScale = 1f;
        pausePanel.SetActive(false);
    }

    // stop time and show the menu panel
    public void Pause()
    {
        paused = true;
        Time.timeScale = 0f;
        pausePanel.SetActive(true);
    }

    // resume time and hide the menu panel
    public void Resume()
    {
        paused = false;
        Time.timeScale = 1f;
        pausePanel.SetActive(false);
    }

    // resume time and hide the menu panel before reloading the scene (resets level objects)
    public void Restart()
    {
        paused = false;
        Time.timeScale = 1f;
        // reload level, don't need to add level name to script when loaded in
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    // 
    public void ExitToSelect()
    {
        paused = false;
        Time.timeScale = 1f;
        SceneManager.LoadScene("LevelSelect");
    }

    public void ExitToDesktop()
    {
        Application.Quit();
    }
}
