using UnityEngine;

public class StandardPest : Simulated
{
    public float detectRadius = 6f;
    
    enum State {Idle, Windup, Lunging, Recovering};
    State currentState = State.Idle;
    Collider2D collider;
    Vector3 startPosition;
    float windupTimer;
    float lunged;
    float lungeDirection;
    bool frozen;

    protected override void Awake()
    {
        base.Awake();
        collider = GetComponent<Collider2D>();
        startPosition = transform.position;
    }

    public override void StartSimulation()
    {
        base.StartSimulation();
        currentState = State.Idle;
        frozen = false;
    }

    public override void StopSimulation()
    {
        base.StopSimulation();
        transform.position = startPosition;
        currentState = State.Idle;
        frozen = false;
    }

    void Update()
    {
        
    }
}
