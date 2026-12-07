
using Unity.VisualScripting;
using UnityEngine;

public class ApplicationController : SingletonMono<ApplicationController>
{
    [Header("Player")]
    public PlayerController player { get; private set; }
    private Vector3 playerStartPosition;

    [Header("Game Settings")]
    public int TotalScore = 0;
    public int Lives { get; private set; }

    private const int StartLives = 3;
    private const int MaxLives = 5;
    private bool isPaused = false;

    [Header("Object Pool")]
    [HideInInspector]
    public SOPoolSpaceObjects PoolSpaceObjects;

    [System.NonSerialized]
    public ObjectPool ObjectPool = new ObjectPool();

    [Header("Wave System")]
    public SOWaveSequence waveSequence;
    public EnemyWavePlayer wavePlayer;
    public EnemyWaveManager waveManager;

    [Header("UI")]
    private UIController ui;

    [RuntimeInitializeOnLoadMethod]
    static void OnInit()
    {
        Instance.Init();
    }

    public void Init()
    {
        // Load ScriptableObjects
        PoolSpaceObjects = Resources.Load<SOPoolSpaceObjects>("PoolSpaceObjects");
        waveSequence = Resources.Load<SOWaveSequence>("WaveSequence");

        // Initialize object pool
        InitObjectPool();

        // Initialize wave systems
        wavePlayer = new EnemyWavePlayer(ObjectPool, Camera.main, PoolSpaceObjects);
        waveManager = new EnemyWaveManager(waveSequence, wavePlayer);

        // Initialize UI and player
        ui = Instantiate(Resources.Load("UI"))
            .GetComponent<UIController>()
            .Init();

        player = Instantiate<PlayerController>(
            Resources.Load<PlayerController>("PlayersShip")
        );

        playerStartPosition = player.transform.position;

        // Subscribe to events
        Enemy.OnEnemyDied += Enemy_OnEnemyDied;
        EnemyWaveManager.OnWaveStarted += WaveManager_OnWaveStarted;
        EnemyWaveManager.OnAllWavesFinished += WaveManager_OnAllWavesFinished;
        Player.OnPlayerDied += Player_OnPlayerDied;
    }

    public void StartNewGame()
    {
        Lives = StartLives;
        TotalScore = 0;

        isPaused = false;
        Time.timeScale = 1f;

        // Reset player
        Player playerComponent = player.GetComponent<Player>();

        player.transform.position = playerStartPosition;
        playerComponent.health = 1f;
        player.gameObject.SetActive(true);

        // Update UI
        ui.ShowUiView<UiViewHUD>();
        ui.GetUiView<UiViewHUD>().UpdateScore(TotalScore);
        ui.GetUiView<UiViewHUD>().UpdateLives(Lives);

        InputController.Instance.SetGameplayInput(true);

        // Start waves
        _ = waveManager.StartWaves();

        // Subscribe to pause input
        InputController.Instance.OnPausePressed -= TogglePauseGame;
        InputController.Instance.OnPausePressed += TogglePauseGame;
    }

    public void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    private void InitObjectPool()
    {
        foreach (PoolEntry entry in PoolSpaceObjects.poolObjects)
        {
            ObjectPool.Register(entry.prefab, entry.colorID, entry.initialSize);
        }
    }

    protected override void OnDestroy()
    {
        // Unsubscribe from events
        Player.OnPlayerDied -= Player_OnPlayerDied;
        Enemy.OnEnemyDied -= Enemy_OnEnemyDied;
        EnemyWaveManager.OnWaveStarted -= WaveManager_OnWaveStarted;
        EnemyWaveManager.OnAllWavesFinished -= WaveManager_OnAllWavesFinished;

        if (InputController.Instance != null)
        {
            InputController.Instance.OnPausePressed -= TogglePauseGame;
        }
    }

    public void ReturnToMainMenu()
    {
        waveManager.StopWaves();

        InputController.Instance.OnPausePressed -= TogglePauseGame;

        isPaused = false;
        Time.timeScale = 1f;

        InputController.Instance.SetGameplayInput(false);

        ObjectPool.ReturnAll();

        ui.ShowUiView<UiViewMainMenu>();
    }

    public void TogglePauseGame()
    {
        isPaused = !isPaused;

        Time.timeScale = isPaused ? 0f : 1f;

        InputController.Instance.SetGameplayInput(!isPaused);

        if (isPaused)
            ui.ShowUiView<UiViewPauseMenu>();
        else
            ui.GetUiView<UiViewPauseMenu>().Hide();
    }

    private void GameOver()
    {
        Debug.Log("GAME OVER");

        ui.ShowUiView<UiViewGameOver>();

        InputController.Instance.OnPausePressed -= TogglePauseGame;
    }

    private async Awaitable SpawnNewPlayer()
    {
        await Awaitable.WaitForSecondsAsync(1f);

        Player playerComponent = player.GetComponent<Player>();

        player.transform.position = playerStartPosition;
        playerComponent.health = 1f;
        player.gameObject.SetActive(true);

        playerComponent.StartCoroutine(
            playerComponent.InvulnerabilityFlash()
        );
    }

    private void Enemy_OnEnemyDied(Vector3 position, int score)
    {
        TotalScore += score;
        ui.GetUiView<UiViewHUD>().UpdateScore(TotalScore);
    }

    private void WaveManager_OnAllWavesFinished(int waveNumber)
    {
        Debug.Log("WAVES FINISHED, YOU WIN!");
    }

    private void WaveManager_OnWaveStarted(int waveNumber)
    {
        Debug.Log("WAVE " + waveNumber + " STARTED!");
    }

    private async void Player_OnPlayerDied(Vector3 position)
    {
        Lives--;

        ui.GetUiView<UiViewHUD>().UpdateLives(Lives);

        if (Lives > 0)
        {
            await SpawnNewPlayer();
        }
        else
        {
            GameOver();
        }
    }

    public void AddLives()
    {
        Lives = Mathf.Min(Lives + 1, MaxLives);

        ui.GetUiView<UiViewHUD>().UpdateLives(Lives);
    }
}
