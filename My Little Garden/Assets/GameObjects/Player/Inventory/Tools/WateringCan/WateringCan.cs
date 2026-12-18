using UnityEngine;

public class WateringCan : Tool
{
    private Animator anim;
    [SerializeField] private ParticleSystem particles;

    void Awake()
    {
        anim = gameObject.GetComponent<Animator>();
    }

    public override void Use()
    {
        anim.SetTrigger("Use");
    }

    public void StartParticleSystem()
    {
        particles.Play();
    }
}
