using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerShooting : MonoBehaviour
{
    public GameObject bulletPrefab;
    public float fireRate = 0.3f;
    public Transform firePoint;

    private float nextFireTime;

    void Update()
    {
        if (GameManager.Instance != null && GameManager.Instance.CurrentState != GameManager.GameState.Playing)
            return;

        bool shouldFire = false;

        // Keyboard: Space to fire, or auto-fire on PC
        Keyboard kb = Keyboard.current;
        if (kb != null && kb.spaceKey.isPressed)
            shouldFire = true;

        // Touch: fire while touching
        if (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.isPressed)
            shouldFire = true;

        // Auto-fire in editor/standalone
        #if UNITY_EDITOR || UNITY_STANDALONE
        shouldFire = true;
        #endif

        if (shouldFire && Time.time >= nextFireTime)
        {
            Fire();
            nextFireTime = Time.time + fireRate;
        }
    }

    void Fire()
    {
        if (bulletPrefab == null) return;

        Vector3 spawnPos = firePoint != null ? firePoint.position : transform.position + Vector3.up * 0.5f;
        Instantiate(bulletPrefab, spawnPos, Quaternion.identity);
    }
}
