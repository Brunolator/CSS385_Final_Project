using UnityEngine;
using UnityEngine.SceneManagement;
public class MainMenu : MonoBehaviour
{
    public void NewGame()
    {
        SaveManager.ResetData();
        SceneManager.LoadScene("LevelSelect");
    }

    public void LoadGame()
    {
        SaveManager.Load();
        SceneManager.LoadScene("LevelSelect");
        
    }

    public void ExitToDesktop()
    {
        Application.Quit();
    }

}
