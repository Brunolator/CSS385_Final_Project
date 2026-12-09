using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class Spring : Simulated
{
    private Collider2D myTrigger;
    public float launchSpd = 10f;
    public float squash = 0.4f;
    public float stretch = 0.25f;
    public float squashTime = 0.05f;
    public float stretchTime = 0.08f;
    public float settleTime = 0.1f;
    public AudioClip launchSound;

    Vector3 baseScale;
    float timer = -1f;
    AudioSource audioSource;

    protected override void Awake()
    {
        baseScale = transform.localScale;
        audioSource = GetComponent<AudioSource>();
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
        Rigidbody2D otherBody = other.attachedRigidbody;
        if (otherBody == null)
        {
            return;
        }
        if (otherBody.bodyType != RigidbodyType2D.Dynamic)
        {
            return;
        }

        // Ignore collisions with whatever touched it
        Physics2D.IgnoreCollision(GetComponent<Collider2D>(), other, true);
        audioSource.PlayOneShot(launchSound, 1f); // Play sound

        // Launch whoever touched it
        float springAngle = (transform.localRotation.eulerAngles.z + 90) % 360;
        float angleRadians = springAngle * Mathf.Deg2Rad;
        Vector2 direction = new Vector2(Mathf.Cos(angleRadians), Mathf.Sin(angleRadians));

        // Also factor in current velocity
        Vector2 sideMovement = new Vector2(otherBody.linearVelocityX, 0f);

        // Decrease launch speed for more rotated angles
        float effectiveLaunchSpeed = launchSpd * (1 - Mathf.Abs(springAngle - 90) / (45 * 5f));

        Vector2 newVelocity = sideMovement + direction * effectiveLaunchSpeed;
        newVelocity.x = Mathf.Min(Mathf.Max(newVelocity.x, -5f), 5f); // Limit horizontal velocity
        otherBody.linearVelocity = newVelocity;

        timer = 0f;
    }

    // Update is called once per frame
    void Update()
    {
        if (timer < 0f)
        {
            return;
        }

        timer += Time.deltaTime;

        float offset;

        if (timer < squashTime)
        {
            offset = Mathf.Lerp(0f, -squash, timer / squashTime);
        }
        else if (timer < squashTime + stretchTime)
        {
            offset = Mathf.Lerp(-squash, stretch, (timer - squashTime) / stretchTime);
        }
        else if (timer < squashTime + stretchTime + settleTime)
        {
            offset = Mathf.Lerp(stretch, 0f, (timer - squashTime - stretchTime) / stretchTime);
        }
        else
        {
            offset = 0f;
            timer = -1f;
        }

        transform.localScale = new Vector3(baseScale.x * (1f - offset * 0.5f), baseScale.y * (1f + offset), baseScale.z);
    }
}
