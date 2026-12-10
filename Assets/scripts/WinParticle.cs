// A particle system that appears only on level completion
using UnityEngine;

[RequireComponent(typeof(ParticleSystem))]
public class WinParticle : Simulated
{
    public AudioClip sfx;
    ParticleSystem particles;
    AudioSource source;

    protected override void Awake()
    {
        base.Awake();
        source = GetComponent<AudioSource>();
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
        source.PlayOneShot(sfx, 1f);
    }
}
