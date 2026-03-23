using UnityEngine;

public class BossEnemy : MonoBehaviour
{
    [Header("Boss Stats")]
    public float health = 50f;
    public float attackRate = 0.5f;
    public GameObject bulletPrefab;
    public float bulletSpeed = 5f;

    [Header("Attack Pattern")]
    public int bulletsPerShot = 3;
    public float spreadAngle = 30f;

    private float attackTimer;

    void Update()
    {
        // Attack pattern
        attackTimer -= Time.deltaTime;
        if (attackTimer <= 0f)
        {
            Attack();
            attackTimer = attackRate;
        }
    }

    void Attack()
    {
        if (bulletPrefab == null) return;

        float startAngle = -spreadAngle / 2f;
        float angleStep = bulletsPerShot > 1 ? spreadAngle / (bulletsPerShot - 1) : 0f;

        for (int i = 0; i < bulletsPerShot; i++)
        {
            float currentAngle = startAngle + angleStep * i;
            // Fire downward (negative Y) with spread
            Vector3 direction = Quaternion.Euler(0, 0, currentAngle) * Vector3.down;

            GameObject bullet = Instantiate(bulletPrefab, transform.position, Quaternion.identity);
            Rigidbody2D rb = bullet.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                rb.linearVelocity = direction * bulletSpeed;
            }

            // Rotate bullet to face direction
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            bullet.transform.rotation = Quaternion.Euler(0, 0, angle - 90);
        }
    }

    public void TakeDamage(float damage)
    {
        health -= damage;
        if (health <= 0f)
        {
            Die();
        }
    }

    void Die()
    {
        // Trigger win when boss is defeated
        if (GameManager.Instance != null)
        {
            GameManager.Instance.GameWin();
        }
        Destroy(gameObject);
    }
}
