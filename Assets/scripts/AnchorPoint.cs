// An anchor point that attaches to any hitbox it collides with, prioritizing physics-simulated ones,
// and if no attachments, falls
using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class AnchorPoint : PhysicsSimulated
{
    Collider2D attachedTo;
    HingeJoint2D attachmentJoint;

    protected override void Awake()
    {
        base.Awake();

        // Set inertia
        GetComponent<Rigidbody2D>().inertia = 0.001f;
    }

    public override void StartSimulation()
    {
        base.StartSimulation();
        CheckAttachment();
    }

    // Attach myself to the given collider
    private void Attach(Collider2D toAttachTo)
    {
        Assert.NotNull(toAttachTo);
        attachedTo = toAttachTo;
        Detatch();

        // Make a HingeJoint2D for the attachment
        attachmentJoint = gameObject.AddComponent<HingeJoint2D>();
        attachmentJoint.autoConfigureConnectedAnchor = false;
        attachmentJoint.connectedBody = toAttachTo.attachedRigidbody;
        attachmentJoint.anchor = Vector2.zero;
        attachmentJoint.connectedAnchor = toAttachTo.transform.InverseTransformPoint(body.position);
    }

    // If I am attached to something, detatch
    private void Detatch()
    {
        Destroy(attachmentJoint);
        attachedTo = null;
    }

    // Checks if the anchor is still overlapping with its attachment
    // If not, destroy connection and try to find a new attachment
    private void CheckAttachment()
    {
        bool stillOverlaps = attachedTo != null && attachedTo.OverlapPoint(body.position);
        if (!stillOverlaps)
        {
            Detatch();
            TryAttachAnchor();
        }
    }

    // Attempts to find an overlapping object to attach the anchor to, prioritizing physics simulated obejcts
    private void TryAttachAnchor()
    {
        List<Collider2D> rawHits = new List<Collider2D>();
        Physics2D.OverlapCollider(myCollider, rawHits);

        // Only keep the colliders the rope should actually attach to
        List<Collider2D> hits = new List<Collider2D>();
        for (int i = 0; i < rawHits.Count; i++)
        {
            // If the current hit is a trigger, only keep it if it's another anchor
            if (rawHits[i].isTrigger && !rawHits[i].TryGetComponent<AnchorPoint>(out AnchorPoint otherAnchor))
            {
                continue;
            }

            // If the current hit is a segment contained in this rope, skip it
            if (transform.parent != null && transform.parent.TryGetComponent<PowerLine>(out PowerLine powerLine)
                && powerLine.GetRope().ContainsSegment(rawHits[i]))
            {
                continue;
            }
            hits.Add(rawHits[i]);
        }

        // If no collisions do nothing
        if (hits.Count == 0)
        {
            return;
        }

        // Look for objects to attach to, prioritizing PhysicsSimulateds
        for (int i = 0; i < hits.Count; i++)
        {
            // If the collider is a PhysicsSimulated, choose that one as selected
            if (hits[i].TryGetComponent<PhysicsSimulated>(out PhysicsSimulated otherPhysicsObject))
            {
                Attach(hits[i]);
                return;
            }
        }

        // If no attachments are physics simulated but there are other ones, choose one that isn't a
        Attach(hits[0]);
    }
}
