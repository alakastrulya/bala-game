using UnityEngine;

public class Hazard : MonoBehaviour
{
    public float explodeTime = 0.4f;
    protected Rigidbody2D rb;


    protected Animator animator;
    protected bool hasLanded;
    protected bool isDestroyed;

    RigidbodyConstraints2D startConstraints;
    float startGravity;

    protected virtual void Awake()
    {
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            startConstraints = rb.constraints;
            startGravity = rb.gravityScale;
        }
    }

    // The object can come back from the pool, so every spawn starts from a clean state.
    protected virtual void OnEnable()
    {
        CancelInvoke();
        hasLanded = false;
        isDestroyed = false;

        var col = GetComponent<Collider2D>();
        if (col != null) col.enabled = true;

        if (rb != null)
        {
            rb.simulated = true;
            rb.constraints = startConstraints;
            rb.gravityScale = startGravity;
            rb.linearVelocity = Vector2.zero;
            rb.angularVelocity = 0f;
        }

        if (animator != null)
        {
            animator.Rebind();
            animator.Update(0f);
        }
    }

    void OnCollisionEnter2D(Collision2D c)
    {
        if (isDestroyed) return;

        if (c.gameObject.CompareTag("Player"))
        {
            OnHitPlayer(c.gameObject.GetComponent<Health>());
            Explode();
            return;
        }

        bool onGround = c.gameObject.CompareTag("Ground");
        bool onHazard = c.gameObject.GetComponent<Hazard>() != null;

        if (onGround || onHazard)
        {
            StopRolling();

            if (!hasLanded)
            {
                hasLanded = true;
                OnLanded();
            }
        }
    }
    protected virtual void OnLanded()
    {
        Pool.Despawn(gameObject, 5f);
    }

    protected virtual void OnHitPlayer(Health player)
    {
        if (player != null) player.TakeDamage(player.GetComponent<Player2D>().Items.hazardDamage);
    }

    public void HitByBullet()
    {
        Explode();
    }

    protected void Explode()
    {
        if (isDestroyed) return;
        isDestroyed = true;

        var col = GetComponent<Collider2D>();
        if (col != null) col.enabled = false;

        if (rb != null) rb.simulated = false;

        if (animator != null)
        {
            animator.SetBool("Explode", true);
            Pool.Despawn(gameObject, explodeTime);
        }
        else
        {
            Pool.Despawn(gameObject);
        }
    }

    void StopRolling()
    {
        if (rb == null) return;

        rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
        rb.angularVelocity = 0f;
        rb.constraints = RigidbodyConstraints2D.FreezePositionX
                       | RigidbodyConstraints2D.FreezeRotation;
    }
}