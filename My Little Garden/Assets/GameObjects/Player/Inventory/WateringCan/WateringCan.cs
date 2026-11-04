using UnityEngine;

public class WateringCan : Item
{
    [SerializeField] private Animator anim;
    [SerializeField] private ParticleSystem particles;

    public void StartParticleSystem()
    {
        particles.Play();
    }
}
