using UnityEngine;

[CreateAssetMenu(fileName = "NewWaveData", menuName = "Space Shooter/Wave Data")]
public class WaveData : ScriptableObject
{
    [Header("Enemy Settings")]
    public GameObject enemyPrefab;
    public int numberOfEnemy = 3;
    public Vector3 formationOffset = new Vector3(0, 2, 0);

    [Header("Path & Speed")]
    [Tooltip("Index of the FlyPath in EnemySpawner's flyPaths array")]
    public int flyPathIndex;
    public float speed = 1f;

    [Header("Wave Timing")]
    public float nextWaveDelay = 5f;

    [Header("Boss")]
    public bool isBossWave;
    public float bossHealth = 50f;
}
