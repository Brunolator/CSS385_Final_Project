using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class KillsOnContact : Simulated
{
    private Collider2D myTrigger;
    LevelManager lvlManager;
    bool triggered;
    HashSet<Collider2D> exceptions;

    protected override void Awake()
    {
        exceptions = new HashSet<Collider2D>();
        lvlManager = FindAnyObjectByType<LevelManager>();
        myTrigger = GetComponents<Collider2D>().FirstOrDefault(c => c.isTrigger);
    }

    public override void StartSimulation()
    {
        base.StartSimulation();

        // Get collisions on first frame of simulation
        List<Collider2D> alreadyColliders = new List<Collider2D>();
        myTrigger.Overlap(alreadyColliders);
        foreach (Collider2D collider in alreadyColliders)
        {
            processCollision(collider);
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        processCollision(other);
    }

    private void processCollision(Collider2D other)
    {
        // if already triggered or other is on the exception list, do nothing
        if (triggered || exceptions.Contains(other))
        {
            return;
        }
        // disable enemy that hits trap (must be during active simulation)
        if (LevelManager.isRunning && other.TryGetComponent<Enemy>(out Enemy enemy))
        {
            enemy.Disable();
            return;
        }
        if (other.TryGetComponent<Walking>(out Walking walking))
        {
            triggered = true;
            walking.OnDead();
            // set level to failed until simulation ends
            lvlManager.OnGoalFailed();
        }
    }

    // Adds a collider for something it shouldn't try to kill
    public void AddException(Collider2D newException)
    {
        exceptions.Add(newException);
    }

    // Update is called once per frame
    void Update()
    {
        // reset if the level isn't simulating
        if (triggered && !LevelManager.isRunning)
        {
            triggered = false;
        }
    }
}
