using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [Header("Wave Data (ScriptableObjects)")]
    public WaveData[] waveDataList;

    [Header("Fly Paths (assign all FlyPath objects here)")]
    public FlyPath[] flyPaths;

    private int currentWave;

    // Start is called before the first frame update
    void Start() => SpawnEnemyWave();

    private void SpawnEnemyWave()
    {
        if (GameManager.Instance != null && GameManager.Instance.CurrentState != GameManager.GameState.Playing)
            return;

        var waveInfo = waveDataList[currentWave];
        var flyPath = flyPaths[waveInfo.flyPathIndex];
        var startPosition = flyPath[0];

        if (waveInfo.isBossWave)
        {
            // Spawn boss
            var boss = Instantiate(waveInfo.enemyPrefab, startPosition, Quaternion.identity);

            var agent = boss.GetComponent<FlyPathAgent>();
            if (agent != null)
            {
                agent.flyPath = flyPath;
                agent.flySpeed = waveInfo.speed;
            }

            var bossEnemy = boss.GetComponent<BossEnemy>();
            if (bossEnemy != null)
            {
                bossEnemy.health = waveInfo.bossHealth;
            }
        }
        else
        {
            // Spawn normal enemies
            for (int i = 0; i < waveInfo.numberOfEnemy; i++)
            {
                var enemy = Instantiate(waveInfo.enemyPrefab, startPosition, Quaternion.identity);

                var agent = enemy.GetComponent<FlyPathAgent>();
                if (agent != null)
                {
                    agent.flyPath = flyPath;
                    agent.flySpeed = waveInfo.speed;
                }

                startPosition += waveInfo.formationOffset;
            }
        }

        currentWave++;
        if (currentWave < waveDataList.Length)
        {
            Invoke(nameof(SpawnEnemyWave), waveInfo.nextWaveDelay);
        }
        else
        {
            // All waves completed - notify GameManager
            if (GameManager.Instance != null)
            {
                Invoke(nameof(NotifyAllWavesComplete), waveInfo.nextWaveDelay);
            }
        }
    }

    private void NotifyAllWavesComplete()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnAllWavesComplete();
        }
    }
}
