using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public enum GameState { Playing, GameOver, Win }

    [Header("Win Condition")]
    [Tooltip("Player wins by surviving this many seconds. Set to 0 to disable timer-based win.")]
    public float survivalTime = 60f;

    [Header("UI References")]
    public GameObject canvasGameOver;
    public GameObject canvasGameWin;

    public GameState CurrentState { get; private set; } = GameState.Playing;

    private float timer;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    void Start()
    {
        timer = survivalTime;

        if (canvasGameOver != null) canvasGameOver.SetActive(false);
        if (canvasGameWin != null) canvasGameWin.SetActive(false);

        Time.timeScale = 1f;
    }

    void Update()
    {
        if (CurrentState != GameState.Playing) return;

        // Survival timer win condition
        if (survivalTime > 0)
        {
            timer -= Time.deltaTime;
            if (timer <= 0f)
            {
                GameWin();
            }
        }
    }

    public float GetRemainingTime() => Mathf.Max(0, timer);

    public void GameOver()
    {
        if (CurrentState != GameState.Playing) return;

        CurrentState = GameState.GameOver;
        if (canvasGameOver != null) canvasGameOver.SetActive(true);
        Time.timeScale = 0f;
    }

    public void GameWin()
    {
        if (CurrentState != GameState.Playing) return;

        CurrentState = GameState.Win;
        if (canvasGameWin != null) canvasGameWin.SetActive(true);
        Time.timeScale = 0f;
    }

    /// <summary>
    /// Called when all spawning waves are complete (alternative win trigger).
    /// Waits a few seconds then triggers win if player is still alive.
    /// </summary>
    public void OnAllWavesComplete()
    {
        if (CurrentState != GameState.Playing) return;
        // Give a short grace period after last wave
        Invoke(nameof(GameWin), 3f);
    }
}
