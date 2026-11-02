using UnityEngine;

public class WateringCan : ItemOld
{
    [SerializeField] private Animator anim;
    [SerializeField] private ParticleSystem particles;

    public override void Use()
    {
        anim.SetTrigger("Use");
    }

    public void StartParticleSystem()
    {
        particles.Play();
    }
}
