[System.Serializable]
public class EnemyWave
{
    public UnityEngine.Transform enemyPrefab;
    public int numberOfEnemy;
    public UnityEngine.Vector3 formationOffset;
    public FlyPath flyPath;
    public float speed;
    public float nextWaveDelay;
}
