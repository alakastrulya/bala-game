using UnityEngine;

public class Syringe : Hazard
{
    const float LifeTime = 6f;

    // called by BossAttack right after Pool.Spawn
    public void Launch(float speed)
    {
        rb.gravityScale = 0f;
        rb.linearVelocity = transform.right * speed;
        Pool.Despawn(gameObject, LifeTime);
    }

    protected override void OnLanded()
    {
        Explode();
    }
}
