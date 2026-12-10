using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;

// saves the overworld level status
public class LevelNode : MonoBehaviour
{
    // level name format is 1-1, 1-2 etc.
    // city levels are 1, mountain is 2, forest is 3, desert is 4, islands are 5, volcano is 6
    public string levelName;
    // notClearFlag is Red
    public GameObject notClearFlag;
    // clearFlag is blue
    public GameObject clearFlag;

    public GameObject lockedFlag;
    public LevelNode prereq;

    // get the current completion status from the level
    public bool isCompleted => SaveManager.IsCompleted(levelName);

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Refresh();
    }

    // Unity system function, detects click input in collision area
    // Toggles level as complete and updates flag sprites
    void OnMouseDown()
    {
        // prevents loading in a level if pause menu is open
        if (PauseMenu.paused || (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject()))
        {
            return;
        }
        // skip if level is already completed
        if (isCompleted)
        {
            Refresh();
        }
        if ((levelName == "1-1") || ((prereq != null) && SaveManager.IsCompleted(prereq.levelName)))
        {
            // Load the scene if it exists
            SceneManager.LoadScene("Level" + levelName);
        }

    }

    // updates flag colors
    public void Refresh()
    {
        // Level is locked if it has no prereq (unless 1-1) or if its prereq is not completed
        if ((prereq == null && levelName != "1-1") || (prereq != null && !SaveManager.IsCompleted(prereq.levelName)))
        {
            lockedFlag.SetActive(true);
            notClearFlag.SetActive(false);
            clearFlag.SetActive(false);
        }
        // level is unlocked and not completed
        else if (!isCompleted)
        {
            lockedFlag.SetActive(false);
            notClearFlag.SetActive(true);
            clearFlag.SetActive(false);
        }
        // level is completed
        else
        {
            lockedFlag.SetActive(false);
            notClearFlag.SetActive(false);
            clearFlag.SetActive(true);
        }
    }
}
