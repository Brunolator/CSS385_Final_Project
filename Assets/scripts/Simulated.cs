// For objects that have behavior when the level is simulated

using System;
using UnityEngine;

public class Simulated : MonoBehaviour, IComparable<Simulated>
{
    protected bool isInSimulation = false;
    // Determines the order of startSimulation() and stopSimulation() calls (lower goes first)
    protected int simulationPriority = 100;

    protected virtual void Awake() { }

    // Save initial object state and start simulating
    public virtual void StartSimulation()
    {
        isInSimulation = true;
    }

    // Returned to object state before the simulation began
    public virtual void StopSimulation()
    {
        isInSimulation = false;
    }

    // Called whenever the level's goal is met
    public virtual void OnLevelGoalMet() { }

    // Called when the level is failed
    public virtual void OnLevelFailed() { }

    // Order the simulateds in ascending order
    public int CompareTo(Simulated other)
    {
        if (other == null) return 1;

        // Sort by priority
        int priorityComparison = simulationPriority.CompareTo(other.simulationPriority);
        if (priorityComparison != 0)
        {
            return priorityComparison;
        }

        // Tie breaker because if they are the same priority, it could delete them for no reason
        return GetEntityId().CompareTo(other.GetEntityId());
    }
}
