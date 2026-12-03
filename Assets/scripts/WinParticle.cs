// A particle system that appears only on level completion
using UnityEngine;

[RequireComponent(typeof(ParticleSystem))]
public class WinParticle : Simulated
{
    ParticleSystem particles;

    protected override void Awake()
    {
        base.Awake();
        particles = GetComponent<ParticleSystem>();
        particles.Stop();
    }

    public override void StopSimulation()
    {
        base.StopSimulation();
        particles.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
    }

    public override void OnLevelGoalMet()
    {
        base.OnLevelGoalMet();
        particles.Play();
    }
}
