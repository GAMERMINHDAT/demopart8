using UnityEngine;

/// <summary>
/// Attached to boundary walls to destroy bullets that go off screen.
/// </summary>
public class BulletDestroyer : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D other)
    {
        Bullet bullet = other.GetComponent<Bullet>();
        if (bullet != null)
        {
            Destroy(other.gameObject);
        }
    }
}
