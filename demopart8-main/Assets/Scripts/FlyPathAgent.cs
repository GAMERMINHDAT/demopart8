using UnityEngine;

public class FlyPathAgent : MonoBehaviour
{
    public FlyPath flyPath;
    public float flySpeed;

    private int nextIndex = 1;

    void Start()
    {
        transform.position = flyPath[0];

        // Auto-create sprite if missing
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (sr != null && sr.sprite == null)
        {
            // Boss gets diamond, normal enemies get triangle
            BossEnemy boss = GetComponent<BossEnemy>();
            if (boss != null)
                sr.sprite = SpriteFactory.CreateDiamond(new Color(1f, 0.2f, 0.8f), 48);
            else
            {
                // Alternate colors based on instance ID
                bool isRed = (GetInstanceID() % 2 == 0);
                Color c = isRed ? new Color(1f, 0.3f, 0.2f) : new Color(0.3f, 0.5f, 1f);
                sr.sprite = SpriteFactory.CreateTriangle(c, false);
            }
            sr.sortingOrder = 9;
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (flyPath == null) return;
        if (nextIndex >= flyPath.waypoints.Length)
        {
            Destroy(gameObject);
            return;
        }

        if (transform.position != flyPath[nextIndex])
        {
            FlyToNextWaypoint();
        }
        else
        {
            nextIndex++;
        }
    }

    private void FlyToNextWaypoint()
    {
        transform.position = Vector3.MoveTowards(transform.position, flyPath[nextIndex], flySpeed * Time.deltaTime);

        // Look at next waypoint
        Vector3 direction = flyPath[nextIndex] - transform.position;
        if (direction != Vector3.zero)
        {
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(0, 0, angle - 90);
        }
    }
}
