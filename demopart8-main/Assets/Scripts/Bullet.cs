using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float speed = 8f;
    public Vector2 direction = Vector2.up;
    public bool isPlayerBullet = true;
    public float damage = 5f;
    public float lifetime = 5f;

    void Start()
    {
        // Auto-create sprite if missing
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (sr != null && sr.sprite == null)
        {
            Color c = isPlayerBullet ? Color.yellow : Color.red;
            sr.sprite = SpriteFactory.CreateRect(c, 4, 12);
            sr.sortingOrder = 8;
        }

        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.linearVelocity = direction.normalized * speed;
        }

        Destroy(gameObject, lifetime);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (isPlayerBullet)
        {
            if (other.CompareTag("Enemy"))
            {
                EnemyHealth eh = other.GetComponent<EnemyHealth>();
                if (eh != null)
                    eh.TakeDamage(damage);

                Destroy(gameObject);
            }
        }
        else
        {
            if (other.CompareTag("Player"))
            {
                PlayerHealth ph = other.GetComponent<PlayerHealth>();
                if (ph != null)
                    ph.TakeDamage(damage);

                Destroy(gameObject);
            }
        }
    }
}
