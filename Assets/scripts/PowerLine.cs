// Parent object script for the power line
using UnityEngine;

public class PowerLine : Simulated
{
    GameObject anchor1;
    PairDraggable anchor1Draggable;
    GameObject anchor2;
    PairDraggable anchor2Draggable;
    public float maxRopeLength = 8;
    Rope rope;

    protected override void Awake()
    {
        // Get the 2 anchors
        Transform anchor1Transform = transform.Find("Anchor1");
        Transform anchor2Transform = transform.Find("Anchor2");
        if (anchor1Transform == null || anchor2Transform == null)
        {
            return;
        }
        anchor1 = anchor1Transform.gameObject;
        anchor2 = anchor2Transform.gameObject;

        // Get the PairDraggable script component from the 2 anchors
        anchor1Draggable = anchor1.GetComponent<PairDraggable>();
        anchor2Draggable = anchor2.GetComponent<PairDraggable>();
        if (anchor1Draggable == null || anchor2Draggable == null)
        {
            return;
        }
        anchor1Draggable.SetMaxDistance(maxRopeLength);
        anchor2Draggable.SetMaxDistance(maxRopeLength);

        // Create the rope
        Rigidbody2D anchor1RB = anchor1.GetComponent<Rigidbody2D>();
        Rigidbody2D anchor2RB = anchor2.GetComponent<Rigidbody2D>();
        if (anchor1RB == null || anchor2RB == null)
        {
            return;
        }
        rope = gameObject.AddComponent<Rope>();
        rope.SetAnchors(anchor1RB, anchor2RB);
        rope.SetMaxRopeLength(maxRopeLength);
    }

    public Rope GetRope()
    {
        return rope;
    }

    void FixedUpdate()
    {
        // Cannot interfere if level is running
        if (LevelManager.isRunning)
        {
            return;
        }

        // If selected, use keyboard input to change the slack of the rope
        if (Selected())
        {
            rope.UpdateRopeOnInput(Dragging());
        }
    }

    private bool Selected()
    {
        return anchor1Draggable.IsSelected() || anchor2Draggable.IsSelected();
    }

    private bool Dragging()
    {
        return anchor1Draggable.IsBeingDragged() || anchor2Draggable.IsBeingDragged(); ;
    }
}
