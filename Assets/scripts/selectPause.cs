using UnityEngine;
using UnityEngine.SceneManagement;

public class selectPause : MonoBehaviour
{
    public GameObject pausePanel;
    public static bool paused { get; private set; }

    public void Awake()
    {
        paused = false;
        pausePanel.SetActive(false);
    }
     // stop time and show the menu panel
    public void Pause()
    {
        paused = true;
        pausePanel.SetActive(true);
    }

    public void Resume()
    {
        paused = false;
        pausePanel.SetActive(false);
    }

    public void ExitToStart()
    {
        paused = false;
        SceneManager.LoadScene("MainMenu");
    }

    public void ExitToDesktop()
    {
        Application.Quit();
    }
}
