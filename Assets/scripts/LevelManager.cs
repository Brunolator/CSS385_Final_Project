// Manages level states (simulation, win conditions, etc)
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelManager : MonoBehaviour
{
    SortedSet<Simulated> simulatedObjects;
    public GameObject winScreen;
    public GameObject loseScreen;
    public GameObject objectSpawnUI;
    public static bool isRunning { get; private set; }
    public static bool hasWon = false;
    public static bool hasLost = false;

    public string levelName;

    void Start()
    {
        // Get a list of all objects that are part of the simulation
        Simulated[] simulatedObjectArray = Object.FindObjectsByType<Simulated>();
        simulatedObjects = new SortedSet<Simulated>(simulatedObjectArray);
        StopSimulation();
        isRunning = false;
    }

    // Start playing the level
    public void StartSimulation()
    {
        // Re-get all simulated objects in scene, then start them
        Simulated[] simulatedObjectArray = Object.FindObjectsByType<Simulated>();
        simulatedObjects = new SortedSet<Simulated>(simulatedObjectArray);
        foreach (Simulated simulatedObject in simulatedObjects)
        {
            simulatedObject.StartSimulation();
        }

        if (objectSpawnUI != null)
        {
            objectSpawnUI.SetActive(false);
        }

        isRunning = true;
    }

    // Stop playing the level
    public void StopSimulation()
    {
        foreach (Simulated simulatedObject in simulatedObjects)
        {
            simulatedObject.gameObject.SetActive(true); // Respawn all dead objects
            simulatedObject.StopSimulation();
        }
        // hide win and lose text
        if (winScreen != null)
        {
            winScreen.SetActive(false);
        }
        if (loseScreen != null)
        {
            loseScreen.SetActive(false);
        }
        if (objectSpawnUI != null)
        {
            objectSpawnUI.SetActive(true);
        }
        isRunning = false;
        hasWon = false;
        hasLost = false;
        Physics2D.simulationMode = SimulationMode2D.FixedUpdate;
        Physics2D.SyncTransforms();
    }

    // Switch to the main menu
    public void ExitToMenu()
    {
        SceneManager.LoadScene("LevelSelect");
    }

    // Save the current level state to hard disc
    /*public void saveLevel()
    {
        // TODO
    }*/

    // To be called on win condition
    public void OnGoalMet()
    {
        if (!isRunning || hasLost)
        {
            return;
        }
        hasWon = true;

        // Tell objects that the goal was met
        foreach (Simulated simulatedObject in simulatedObjects)
        {
            simulatedObject.OnLevelGoalMet();
        }

        // display win text
        if (winScreen != null)
        {
            winScreen.SetActive(true);
        }
        if (levelName != null)
        {
            SaveManager.CompleteLevel(levelName);
        }
    }

    public void OnGoalFailed()
    {
        if (!isRunning || hasWon)
        {
            return;
        }
        hasLost = true;

        // Tell objects that the goal was failed
        foreach (Simulated simulatedObject in simulatedObjects)
        {
            simulatedObject.OnLevelFailed();
        }

        // display lose text
        if (loseScreen != null)
        {
            loseScreen.SetActive(true);
        }
        //Physics2D.simulationMode = SimulationMode2D.Script;
    }
}
