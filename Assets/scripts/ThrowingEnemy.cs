using Unity.VisualScripting;
using UnityEngine;

public class ThrowingEnemy : Enemy
{
    public Sprite projectileSprite;
    enum State { Idle, Charging, Throwing, Retrieving, Unarmed };
    State currentState = State.Idle;
    Vector3 startPosition;
    float timeStartedCharging = 0;
    float timeLastThrownProjectile = -1;
    float chargeTime = 2f;
    float maxThrowTime = 4f;
    GameObject projectileObj;
    Collider2D projectileCollider;
    BoxCollider2D projectileTrigger;
    Projectile projectileScript;
    Walking targetedPlayer;

    protected override void Awake()
    {
        base.Awake();

        currentState = State.Idle;
        startPosition = transform.position;

        CreateProjectile(); // Create the projectile
    }

    public override void StartSimulation()
    {
        base.StartSimulation();
        startPosition = transform.position;
        currentState = State.Idle;
        timeStartedCharging = Time.time;
    }

    public override void StopSimulation()
    {
        base.StopSimulation();
        transform.position = startPosition;
        currentState = State.Idle;
    }

    bool firstUpdate = true;
    void FixedUpdate()
    {
        // On the first fixed update, move my projectile to me
        if (firstUpdate)
        {
            firstUpdate = false;
            projectileScript.Teleport((Vector2)transform.position);
        }

        // Do nothing if not simulating
        if (!isInSimulation)
        {
            return;
        }

        // If the projectile is dead, I am now unarmed
        if (!projectileObj.activeSelf)
        {
            currentState = State.Unarmed;
        }

        if (currentState == State.Idle)
        {
            // Waiting for a player to come near

            // If in range of player, target them
            targetedPlayer = FindPlayerInRange();
            if (targetedPlayer != null)
            {
                currentState = State.Charging;
                timeStartedCharging = Time.time;
            }
        }
        else if (currentState == State.Charging)
        {
            // Has projectile, charging to throw

            // If enough time has passed, throw projectile
            if (Time.time - timeStartedCharging >= chargeTime)
            {
                currentState = State.Throwing;
                timeLastThrownProjectile = Time.time;
                Physics2D.IgnoreCollision(collider, projectileCollider, true);
                projectileScript.LaunchTowardsObject(targetedPlayer.gameObject);
            }
        }
        else if (currentState == State.Throwing)
        {
            // Will be in this state if recently threw projectile

            // If it has been maxThrowTime time, retrieve the object
            if (Time.time - timeLastThrownProjectile >= maxThrowTime)
            {
                currentState = State.Retrieving;
                projectileScript.GoTowardsObject(gameObject);
            }
        }
        else if (currentState == State.Retrieving)
        {
            // If in this state the projectile is coming towards me

            // If the projectile has reached me, go to idle
            if (collider.IsTouching(projectileTrigger))
            {
                currentState = State.Idle;
                projectileScript.Teleport((Vector2)transform.position);
            }
        }
    }

    private void CreateProjectile()
    {
        projectileObj = new GameObject(name + "-projectile");
        projectileObj.transform.localScale = new Vector3(0.5f, 0.5f, 1f);

        // Make the sprite
        SpriteRenderer spriteRenderer = projectileObj.AddComponent<SpriteRenderer>();
        if (projectileSprite == null)
        {
            projectileSprite = Sprite.Create(
                Texture2D.whiteTexture,
                new Rect(0, 0, Texture2D.whiteTexture.width, Texture2D.whiteTexture.height),
                new Vector2(0.5f, 0.5f), Texture2D.whiteTexture.width
            );
            spriteRenderer.color = new Color(0.8f, 0.3f, 0.1f, 1f);
        }
        spriteRenderer.sprite = projectileSprite;

        spriteRenderer.sortingLayerName = "ThrowingProjectile";
        spriteRenderer.material = new Material(Shader.Find("Universal Render Pipeline/2D/Sprite-Unlit-Default"));

        // Add physics components
        Rigidbody2D projectileBody = projectileObj.AddComponent<Rigidbody2D>();
        projectileCollider = projectileObj.AddComponent<BoxCollider2D>();
        // Disable collisions with my own projectile
        Physics2D.IgnoreCollision(collider, projectileCollider, true);
        // Make bouncy
        PhysicsMaterial2D bouncy = Resources.Load<PhysicsMaterial2D>("Materials/Bouncy");
        projectileCollider.sharedMaterial = bouncy;
        // Add the projectile's trigger
        projectileTrigger = projectileObj.AddComponent<BoxCollider2D>();
        projectileTrigger.isTrigger = true;
        projectileTrigger.size = new Vector3(1.4f, 1.4f, 1.4f);
        // Make kill things on contact
        KillsOnContact projectileKillScript = projectileBody.AddComponent<KillsOnContact>();
        projectileKillScript.AddException(collider); // Make not kill myself

        // Add the script
        projectileScript = projectileObj.AddComponent<Projectile>();
    }
}
