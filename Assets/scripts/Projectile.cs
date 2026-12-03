using UnityEngine;

public class Projectile : PhysicsSimulated
{
    Collider2D goingTowardsCollider;
    bool goingTowardsAnObject = false;
    float goingTowardsObjectSpeed = 0.05f;
    Vector2 toTeleport;
    bool needsToTeleport;

    void FixedUpdate()
    {
        if (isInSimulation && goingTowardsAnObject)
        {
            Vector3 direction = (goingTowardsCollider.transform.position - transform.position).normalized;
            Vector3 newPosition = transform.position + direction * goingTowardsObjectSpeed;
            body.MovePosition((Vector2)newPosition);
        }

        if (needsToTeleport)
        {
            body.MovePosition(toTeleport);
            needsToTeleport = false;
        }
    }

    public override void StartSimulation()
    {
        base.StartSimulation();
        body.bodyType = RigidbodyType2D.Kinematic;
    }

    // Send myself on a curve that hits the current location of the given object
    public void LaunchTowardsObject(GameObject other)
    {
        // Calculate the path that will land on other
        body.bodyType = RigidbodyType2D.Dynamic;
        GetComponent<Collider2D>().enabled = true;
        Vector2 distance = other.transform.position - transform.position;
        float gravity = Mathf.Abs(Physics2D.gravity.y * body.gravityScale);
        float flightTime = distance.magnitude / 10;
        float vx = distance.x / flightTime;
        float vy = (distance.y + 0.5f * gravity * flightTime * flightTime) / flightTime;
        body.linearVelocity = new Vector2(vx, vy);
    }

    // Turn off all collisions and slowly move towards the given object until reached
    public void GoTowardsObject(GameObject other)
    {
        goingTowardsCollider = other.GetComponent<Collider2D>();
        goingTowardsAnObject = true;
        body.bodyType = RigidbodyType2D.Kinematic;
        body.linearVelocity = Vector2.zero;
        body.angularVelocity = 0f;
        GetComponent<Collider2D>().enabled = false;
    }

    public void Teleport(Vector2 position)
    {
        toTeleport = position;
        needsToTeleport = true;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        // If entered a spike trap while not going towards an object, disable myself
        if (!goingTowardsAnObject && other != myCollider && other.GetComponentInParent<KillsOnContact>() != null)
        {
            gameObject.SetActive(false);
        }

        // If reached the object currently going towards, stop going towards it
        if (goingTowardsAnObject && other == goingTowardsCollider)
        {
            goingTowardsAnObject = false;
        }
    }
}
