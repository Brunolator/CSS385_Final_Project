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

    // reset player object status
    public override void StopSimulation()
    {
        base.StopSimulation();
        transform.position = startPosition;
        currentState = State.Idle;
        cooldownTimer = 0f;
        frozen = false;
    }

    // freeze player 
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
        // don't update player state if not simulating, level already over or player object is disabled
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
                // change direction and count down windup timer before lunging
                sprite.flipX = lungeDirection == 1f;
                windupTimer -= Time.fixedDeltaTime;
                // if timer is finished, start lunging
                if(windupTimer <= 0f)
                {
                    lunged = 0f;
                    currentState = State.Lunging;
                }
                break;
            case State.Lunging:
                // lunge
                Lunge();
                break;
            case State.Recovering:
                // return back to start position
                transform.position = Vector3.MoveTowards(transform.position, startPosition, returnSpeed * Time.fixedDeltaTime);
                // when back at start position, start idling again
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
            // skip this object in detection
            if(hit.collider == collider)
            {
                continue;
            }
            // skip any passable objects
            if (hit.collider.isTrigger)
            {
                continue;
            }

            // calculate distance to object
            transform.position += (Vector3) (direction * hit.distance);

            if(hit.collider.GetComponentInParent<Walking>() != null)
            {
                lvlManager.OnGoalFailed();
            }
            StartRecovering();
            return;
        }
        // move the position by a little bit (step)
        transform.position += (Vector3)(direction * step);
        lunged += step;
        // stop moving if lunged far enough, begin recovering
        if(lunged >= lungeDistance)
        {
            StartRecovering();
        }
    }

    // transition to recovering state, intialize cooldown timer
    void StartRecovering()
    {
        // flip when going back
        sprite.flipX = !sprite.flipX;
        cooldownTimer = cooldownTime;
        currentState = State.Recovering;
    }

    // return walking script attached to the player (used to help find parent later)
    Walking FindPlayerInRange()
    {
        Vector2 size = new Vector2(detectRange * 2f, detectHeight);
        // find nearby collision objects
        Collider2D[] nearby = Physics2D.OverlapBoxAll(collider.bounds.center, size, 0f);
        // cycle through colliders till player is found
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
