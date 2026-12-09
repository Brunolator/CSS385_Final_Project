using System.Collections.Generic;
using UnityEngine;

public class KillsOnContact : MonoBehaviour
{
    LevelManager lvlManager;
    bool triggered;
    HashSet<Collider2D> exceptions;

    void Awake()
    {
        exceptions = new HashSet<Collider2D>();
        lvlManager = FindAnyObjectByType<LevelManager>();
    }

    void Start()
    {

    }

    void OnTriggerEnter2D(Collider2D other)
    {
        processCollision(other);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        processCollision(collision.collider);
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
