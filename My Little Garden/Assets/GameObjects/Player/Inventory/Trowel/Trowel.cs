using UnityEngine;

public class Trowel : ItemOld
{
    [SerializeField] private Animator anim;

    public override void Use()
    {
        anim.SetTrigger("Use");
    }
}
