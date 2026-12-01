using UnityEngine;

public class Projectile : PhysicsSimulated
{
    Collider2D goingTowardsCollider;
    bool goingTowardsAnObject = false;
    float goingTowardsObjectSpeed = 0.05f;

    void FixedUpdate()
    {
        if (isInSimulation && goingTowardsAnObject)
        {
            Vector3 direction = (goingTowardsCollider.transform.position - transform.position).normalized;
            Vector3 newPosition = transform.position + direction * goingTowardsObjectSpeed;
            body.MovePosition((Vector2)newPosition);
        }
    }

    public override void StartSimulation()
    {
        base.StartSimulation();
        body.bodyType = RigidbodyType2D.Kinematic;
    }

    public void LaunchTowardsObject(GameObject other)
    {
        // Calculate the path that will land on other
        body.bodyType = RigidbodyType2D.Dynamic;
        Vector2 distance = other.transform.position - transform.position;
        float gravity = Mathf.Abs(Physics2D.gravity.y * body.gravityScale);
        float flightTime = distance.magnitude / 10;
        float vx = distance.x / flightTime;
        float vy = (distance.y + 0.5f * gravity * flightTime * flightTime) / flightTime;
        body.linearVelocity = new Vector2(vx, vy);
    }

    public void GoTowardsObject(GameObject other)
    {
        goingTowardsCollider = other.GetComponent<Collider2D>();
        goingTowardsAnObject = true;
        body.bodyType = RigidbodyType2D.Kinematic;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        // If entered a spike trap while not going towards an object, disable myself
        if (!goingTowardsAnObject && other.GetComponentInParent<SpikeTrap>() != null)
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
