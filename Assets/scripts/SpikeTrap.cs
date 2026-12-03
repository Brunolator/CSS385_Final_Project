using UnityEngine;

public class SpikeTrap : MonoBehaviour
{
    LevelManager lvlManager;
    bool triggered;

    void Awake()
    {
        lvlManager = FindAnyObjectByType<LevelManager>();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        // if already triggered, do nothing
        if (triggered)
        {
            return;
        }
        // disable enemy that hits trap
        if (other.GetComponentInParent<Enemy>() != null)
        {
            Enemy enemy = other.GetComponentInParent<Enemy>();
            enemy.Disable();
            return;
        }
        // if the other object colliding is not a walking item, skip
        if (other.GetComponentInParent<Walking>() == null)
        {
            return;
        }
        triggered = true;
        // set level to failed until simulation ends
        lvlManager.OnGoalFailed();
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
