using UnityEngine;
using UnityEngine.SceneManagement;
public class MainMenu : MonoBehaviour
{
    // clear game data and load in instructions menu
    public void NewGame()
    {
        SaveManager.ResetData();
        SceneManager.LoadScene("Instructions");
    }

    // load existing game data from persistent file path
    public void LoadGame()
    {
        SaveManager.Load();
        SceneManager.LoadScene("LevelSelect");
        
    }

    // quit game
    public void ExitToDesktop()
    {
        Application.Quit();
    }

}
