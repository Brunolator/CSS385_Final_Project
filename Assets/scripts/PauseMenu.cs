using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

[System.Serializable]
public class PauseTheme
{
    public string title = "Pause";
    public string resumeLabel = "Resume";
    public string restartLabel = "Restart";
    public string selectLabel = "Level Select";
    public string exitLabel = "Exit to Desktop";

    public Sprite buttonSprite;
    public Color buttonColor = Color.white; // default to white
    public Color textColor = Color.white; // default to white
    public Color panelColor = Color.grey;
    public Color buttonOutlineColor = Color.black; // default to black
    public Color panelOutlineColor = Color.black; // default to black
}

public class PauseMenu : MonoBehaviour
{
    
    public GameObject pausePanel;
    public int biome;
    public PauseTheme[] themes = new PauseTheme[6];

    public TMP_Text pauseText;
    public TMP_Text resumeText;
    public TMP_Text restartText;
    public TMP_Text selectText;
    public TMP_Text exitText;
    public Image[] buttonSprites;
    public Image panel;

    public static bool paused {get; private set;}
    
    // initially hide the menu
    void Awake()
    {
        paused = false;
        Time.timeScale = 1f;
        pausePanel.SetActive(false);
    }

    void Start()
    {
        SetTheme();
    }

    void SetTheme()
    {
        PauseTheme theme = themes[biome];
        if(theme == null)
        {
            return;
        }

        SetText(pauseText, theme.title, theme);
        SetText(resumeText, theme.resumeLabel, theme);
        SetText(restartText, theme.restartLabel, theme);
        SetText(selectText, theme.selectLabel, theme);
        SetText(exitText, theme.exitLabel, theme);

        foreach (Image spr in buttonSprites)
        {
            spr.sprite = theme.buttonSprite;
            spr.color = theme.buttonColor;
            Outline outline = spr.GetComponent<Outline>();
            outline.effectColor = theme.buttonOutlineColor;
        }
        panel.color = theme.panelColor;
        Outline panelOutline = panel.GetComponent<Outline>();
        panelOutline.effectColor = theme.panelOutlineColor;
    }

    void SetText(TMP_Text label, string text, PauseTheme theme)
    {
        label.text = text;
        label.color = theme.textColor;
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
