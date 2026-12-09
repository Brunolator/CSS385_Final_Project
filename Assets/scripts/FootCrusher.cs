using UnityEngine;

public class FootCrusher : Enemy
{
    public Vector2 detectSize = new Vector2(1f, 0.2f);
    public float detectDistance = 6f;

    public float fallDistance = 5f;
    public float fallSpeed = 18f;
    public float riseSpeed = 3f;
    public float restTime = 0.5f;

    enum State { Waiting, Falling, Resting, Rising };
    State currentState = State.Waiting;
    Vector3 startPosition;
    float restTimer;
    float fallen;
    bool frozen;

    // set up start position and initial collider
    protected override void Awake()
    {
        base.Awake();
        startPosition = transform.position;
        if (lvlManager == null)
        {
            lvlManager = FindAnyObjectByType<LevelManager>();
        }
    }

    // begin simulation and reset state to Waiting
    public override void StartSimulation()
    {
        base.StartSimulation();
        currentState = State.Waiting;
        frozen = false;
    }

    // reset everything and end simulation
    public override void StopSimulation()
    {
        base.StopSimulation();
        transform.position = startPosition;
        currentState = State.Waiting;
        frozen = true;
    }

    // freeze if the goal is met
    public override void OnLevelGoalMet()
    {
        frozen = true;
    }

    // freeze if the level is failed
    public override void OnLevelFailed()
    {
        frozen = true;
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        // keep foot in starting position and keep state in waiting if the level isn't running
        if (!isInSimulation || frozen || dead)
        {
            return;
        }
        // switch between waiting, falling (going to crush the player), resting (foot remains where it is for a few seconds) and rising (foot goes back up)
        switch (currentState)
        {
            // waiting state, check if player is below and fall if it is
            case State.Waiting:
                if (PlayerBelow())
                {
                    fallen = 0f;
                    currentState = State.Falling;
                }
                break;
            // falling state, drop the foot onto the player or whatever is in the way
            case State.Falling:
                Fall();
                break;
            // resting state, keep foot where it is until the timer ends
            case State.Resting:
                restTimer -= Time.fixedDeltaTime;
                if (restTimer <= 0f)
                {
                    currentState = State.Rising;
                }
                break;
            // rising state, foot returns to the original position
            case State.Rising:
                transform.position += Vector3.up * riseSpeed * Time.fixedDeltaTime;
                if (transform.position.y >= startPosition.y)
                {
                    transform.position = startPosition;
                    currentState = State.Waiting;
                }
                break;
        }
    }

    void Fall()
    {

        float step = Mathf.Min(fallSpeed * Time.fixedDeltaTime, fallDistance - fallen);
        // find colliders south of the foot
        RaycastHit2D[] hits = Physics2D.BoxCastAll(collider.bounds.center, collider.bounds.size, 0f, Vector2.down, step);
        foreach (RaycastHit2D hit in hits)
        {
            // skip over current collider
            if (hit.collider == collider)
            {
                continue;
            }
            //ignore non goals or other triggers
            if (hit.collider.isTrigger)
            {
                continue;
            }

            transform.position += Vector3.down * hit.distance;
            // if collider is a walking object (character), stomp down
            Walking walking = hit.collider.GetComponentInParent<Walking>();
            if (walking != null)
            {
                KillWalking(walking);
            }
            StartResting();
            return;
        }
        // if player is not hit, keep lowering
        transform.position += Vector3.down * step;
        fallen += step;
        if (fallen >= fallDistance)
        {
            StartResting();
        }
    }
    // change current state to resting (keeps foot where it is after stomping)
    void StartResting()
    {
        restTimer = restTime;
        currentState = State.Resting;
    }

    // determine if object is below 
    bool PlayerBelow()
    {
        // get objects below the foot
        Vector2 origin = new Vector2(collider.bounds.center.x, collider.bounds.center.y);
        RaycastHit2D[] hits = Physics2D.BoxCastAll(origin, detectSize, 0f, Vector2.down, detectDistance);
        foreach (RaycastHit2D hit in hits)
        {
            // skip over current collider
            if (hit.collider == collider)
            {
                continue;
            }
            // skip over goals and similar triggers
            if (hit.collider.isTrigger)
            {
                continue;
            }
            // check if player is under the foot, if yes, return true
            if (hit.collider.GetComponentInParent<Walking>() != null)
            {
                return true;
            }
        }
        // player not found, return false
        return false;
    }
}

