using UnityEngine;

public class StandardPest : Enemy
{
    public LevelManager lvlManager;
    public float detectRange = 6f;
    public float detectHeight = 1f;
    public float windup = 0.4f;
    public float lungeSpd = 14f;
    public float lungeDistance = 6f;
    public float returnSpeed = 3f;
    public float cooldownTime = 1.5f;
    
    enum State {Idle, Windup, Lunging, Recovering};
    State currentState = State.Idle;
    Collider2D collider;
    Vector3 startPosition;
    float cooldownTimer;
    float windupTimer;
    // distance covered during current lunge
    float lunged;
    // direction of lunge
    float lungeDirection;
    bool frozen;

    // initialize collider and start position
    protected override void Awake()
    {
        base.Awake();
        collider = GetComponent<Collider2D>();
        startPosition = transform.position;
    }

    // set initial pest state to idle
    public override void StartSimulation()
    {
        base.StartSimulation();
        currentState = State.Idle;
        cooldownTimer = 0f;
        frozen = false;
    }

    public override void StopSimulation()
    {
        base.StopSimulation();
        transform.position = startPosition;
        currentState = State.Idle;
        cooldownTimer = 0f;
        frozen = false;
    }

    public override void OnLevelGoalMet()
    {
        frozen = true;
    }

    public override void OnLevelFailed()
    {
        frozen = true;
    }

    void FixedUpdate()
    {
        if(!isInSimulation || frozen || dead)
        {
            return;
        }

        switch (currentState)
        {
            case State.Idle:
                cooldownTimer -= Time.fixedDeltaTime;
                // keep idling if in cooldown
                if(cooldownTimer > 0f)
                {
                    break;
                }
                Walking player = FindPlayerInRange();
                if(player != null)
                {
                    float dir = player.transform.position.x - transform.position.x;
                    if(dir < 0)
                    {
                        lungeDirection = -1f;
                    } else
                    {
                        lungeDirection = 1f;
                    }
                    // windup and switch to windup state
                    windupTimer = windup;
                    currentState = State.Windup;
                }
                break;
            case State.Windup:
                windupTimer -= Time.fixedDeltaTime;
                if(windupTimer <= 0f)
                {
                    lunged = 0f;
                    currentState = State.Lunging;
                }
                break;
            case State.Lunging:
                Lunge();
                break;
            case State.Recovering:
                transform.position = Vector3.MoveTowards(transform.position, startPosition, returnSpeed * Time.fixedDeltaTime);
                if(transform.position == startPosition)
                {
                    currentState = State.Idle;
                }
                break;
        }
    }

    void Lunge()
    {
        // lunge in either left or right direction, up and down are disabled with 0f
        Vector2 direction = new Vector2(lungeDirection, 0f);
        // how much to move at current time
        float step = Mathf.Min(lungeSpd * Time.fixedDeltaTime, lungeDistance - lunged);
        // find all colliders
        RaycastHit2D[] hits = Physics2D.BoxCastAll(collider.bounds.center, collider.bounds.size, 0f, direction, step);
        foreach (RaycastHit2D hit in hits)
        {
            if(hit.collider == collider)
            {
                continue;
            }
            if (hit.collider.isTrigger)
            {
                continue;
            }

            transform.position += (Vector3) (direction * hit.distance);

            if(hit.collider.GetComponentInParent<Walking>() != null)
            {
                lvlManager.OnGoalFailed();
            }
            StartRecovering();
            return;
        }

        transform.position += (Vector3)(direction * step);
        lunged += step;
        if(lunged >= lungeDistance)
        {
            StartRecovering();
        }
    }

    void StartRecovering()
    {
        cooldownTimer = cooldownTime;
        currentState = State.Recovering;
    }

    Walking FindPlayerInRange()
    {
        Vector2 size = new Vector2(detectRange * 2f, detectHeight);
        Collider2D[] nearby = Physics2D.OverlapBoxAll(collider.bounds.center, size, 0f);

        foreach (Collider2D c in nearby)
        {
            if(c == collider || c.isTrigger)
            {
                continue;
            }
            if(c.GetComponentInParent<Walking>() != null)
            {
                return c.GetComponentInParent<Walking>();
            }
        }

        return null;
    }
}
