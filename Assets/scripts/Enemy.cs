using UnityEngine;

// shared class for enemy npcs to share similar behavior when interacting with harmful elements of the environment
public class Enemy : Simulated
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    protected bool dead;

    protected SpriteRenderer sprite;
    Color originalColor;

    protected override void Awake()
    {
        base.Awake();
        sprite = GetComponentInChildren<SpriteRenderer>();
        if(sprite != null)
        {
            originalColor = sprite.color;
        }
    }

    public override void StopSimulation()
    {
        base.StopSimulation();
        dead = false;
        if(sprite != null)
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
        if(sprite != null)
        {
            sprite.color = Color.red;
        }
    }
}
