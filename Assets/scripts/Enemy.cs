using UnityEngine;

// shared class for enemy npcs to share similar behavior when interacting with harmful elements of the environment
public class Enemy : Simulated
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    public float detectRange;
    public float detectHeight;
    protected bool dead;
    protected SpriteRenderer sprite;
    protected Color originalColor;
    protected Collider2D collider;
    protected LevelManager lvlManager;

    protected override void Awake()
    {
        base.Awake();
        lvlManager = FindAnyObjectByType<LevelManager>();
        collider = GetComponent<Collider2D>();
        sprite = GetComponentInChildren<SpriteRenderer>();
        if (sprite != null)
        {
            originalColor = sprite.color;
        }
    }

    public override void StopSimulation()
    {
        base.StopSimulation();
        dead = false;
        if (sprite != null)
        {
            sprite.color = originalColor;
        }
    }

    public void Disable()
    {
        if (dead)
        {
            return;
        }
        dead = true;
        if (sprite != null)
        {
            sprite.color = Color.red;
        }
    }

    protected void KillWalking(Walking walking)
    {
        walking.OnDead();
        lvlManager.OnGoalFailed();
    }

    // Returns any walking objects in the given detection range
    // return walking script attached to the player (used to help find parent later)
    protected Walking FindPlayerInRange()
    {
        Vector2 size = new Vector2(detectRange * 2f, detectHeight);
        // find nearby collision objects
        Collider2D[] nearby = Physics2D.OverlapBoxAll(collider.bounds.center, size, 0f);
        // cycle through colliders till player is found
        foreach (Collider2D c in nearby)
        {
            if (c == collider || c.isTrigger)
            {
                continue;
            }
            if (c.GetComponentInParent<Walking>() != null)
            {
                return c.GetComponentInParent<Walking>();
            }
        }

        return null;
    }
}
