using UnityEngine;

public class Seed : Hazard
{
    const float LifeTime = 6f;

    [HideInInspector] public int damage;

    protected override void Awake()
    {
        base.Awake();
        GetComponent<Collider2D>().isTrigger = true;
    }

    // called by MouseShooter right after Pool.Spawn
    public void Launch(float speed)
    {
        rb.gravityScale = 0f;
        rb.linearVelocity = transform.right * speed;
        Pool.Despawn(gameObject, LifeTime);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (isDestroyed || !other.CompareTag("Player")) return;

        OnHitPlayer(other.GetComponent<Health>());
        Explode();
    }

    protected override void OnHitPlayer(Health player)
    {
        if (player != null) player.TakeDamage(damage);
    }
}
