using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    public float maxHealth = 10f;
    private float currentHealth;

    void Start()
    {
        currentHealth = maxHealth;
    }

    public void TakeDamage(float damage)
    {
        currentHealth -= damage;

        // Flash red
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (sr != null)
        {
            StartCoroutine(FlashDamage(sr));
        }

        if (currentHealth <= 0f)
        {
            // Check if boss
            BossEnemy boss = GetComponent<BossEnemy>();
            if (boss != null)
            {
                boss.TakeDamage(damage);
                // Boss handles its own death
                if (boss.health > 0) return;
            }

            Die();
        }
    }

    System.Collections.IEnumerator FlashDamage(SpriteRenderer sr)
    {
        Color original = sr.color;
        sr.color = Color.white;
        yield return new WaitForSeconds(0.05f);
        sr.color = original;
    }

    void Die()
    {
        Destroy(gameObject);
    }
}
