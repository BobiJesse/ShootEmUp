using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem.XInput;

public class ApplicationController : SingletonMono<ApplicationController>
{
    public PlayerController player { get; private set; }
    private UIController ui;

    [HideInInspector]
    public SOPoolSpaceObjects PoolSpaceObjects;
    public SOWaveSequence waveSequence;

    public EnemyWavePlayer wavePlayer;
    public EnemyWaveManager waveManager;

    public int TotalScore = 0;
    private const int StartLives = 3;
    private const int MaxLives = 5;
    private bool isPaused = false;

    private Vector3 playerStartPosition;

    public AudioClip moreLivesSound;

    public int Lives { get; private set; }

    [System.NonSerialized]
    public ObjectPool ObjectPool = new ObjectPool();

    [RuntimeInitializeOnLoadMethod]
    static void OnInit()
    {
        Instance.Init();
    }

    public void Init()
    {
        //Load Scriptable object with a list of prefab references
        PoolSpaceObjects = Resources.Load<SOPoolSpaceObjects>("PoolSpaceObjects");

        waveSequence = Resources.Load<SOWaveSequence>("WaveSequence");
        //Then initialize pool(s) with amount of initialSize
        InitObjectPool();

        wavePlayer = new EnemyWavePlayer(ObjectPool, Camera.main, PoolSpaceObjects);
        waveManager = new EnemyWaveManager(waveSequence, wavePlayer);

        ui = Instantiate(Resources.Load("UI")).GetComponent<UIController>().Init();
        player = Instantiate<PlayerController>(Resources.Load<PlayerController>("PlayersShip"));
        playerStartPosition = player.transform.position;

        //Start listening events
        //PlayerController.OnPlayerDied += PlayerController_OnPlayerDied;
        Enemy.OnEnemyDied += Enemy_OnEnemyDied;
        EnemyWaveManager.OnWaveStarted += WaveManager_OnWaveStarted;
        EnemyWaveManager.OnAllWavesFinished += WaveManager_OnAllWavesFinished;
        Player.OnPlayerDied += Player_OnPlayerDied;
    }

    public void StartNewGame()
    {
        Lives = StartLives;
        TotalScore = 0;

        // Reactivate and reset the player
        player.transform.position = playerStartPosition;
        player.GetComponent<Player>().health = 1f;
        player.gameObject.SetActive(true);

        ui.ShowUiView<UiViewHUD>();
        ui.GetUiView<UiViewHUD>().UpdateScore(TotalScore);
        ui.GetUiView<UiViewHUD>().UpdateLives(Lives);
        InputController.Instance.SetGameplayInput(true);
        //SpawnNewPlayer();
        Awaitable awaitable = waveManager.StartWaves();
        InputController.Instance.OnPausePressed += TogglePauseGame;
        //Awaitable awaitable = NewGameSequence();
        //awaitable.Cancel(); <-- jos awaitable tarvitsee lopettaa, se voidaan tehdä Cancel-metodilla (tai tokenilla, mutta tämä on helpompi tapa)
    }
    private async Awaitable NewGameSequence()
    {
        for (int i = 0; i < 10; i++)
        {
            for (int j = 3; j > 0; j--)
            {
                Debug.Log(j + "...");
                await Awaitable.WaitForSecondsAsync(1f);
            }
                SpawnTestEnemies(6);
            await Awaitable.WaitForSecondsAsync(5f);
        }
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

    private void SpawnTestEnemies(int count)
    {
        for (int i = 0; i < count; i++)
        {
            Enemy enemy = ObjectPool.Get(PoolSpaceObjects.poolObjects[Random.Range(0, 3)].prefab as Enemy);

            enemy.transform.position =
                CameraHelper.GetSpawnPositionAbove(
                    enemy.mainSpriteRenderer,
                    Camera.main,
                    i,
                    count);

            enemy.EnemyInit();
        }
    }

    protected override void OnDestroy()
    {
        //Stop listening events(even though this is Singleton)
        //PlayerController.OnPlayerDied -= PlayerController_OnPlayerDied;
        Player.OnPlayerDied -= Player_OnPlayerDied;
        Enemy.OnEnemyDied -= Enemy_OnEnemyDied;
        EnemyWaveManager.OnWaveStarted -= WaveManager_OnWaveStarted;
        EnemyWaveManager.OnAllWavesFinished -= WaveManager_OnAllWavesFinished;
        InputController.Instance.OnPausePressed -= TogglePauseGame;
    }

    public void ReturnToMainMenu()
    {
        waveManager.StopWaves();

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

    //private async Awaitable SpawnNewPlayer()
    //{
    //    await Awaitable.WaitForSecondsAsync(1f);
    //    //Instance.ObjectPool.GetSpaceObjectOfColor<PlayerController>(Color.royalBlue);
    //    Instance.ObjectPool.GetSpaceObjectOfColor<PlayerController>((Color32)Color.royalBlue);
    //}

    private async Awaitable SpawnNewPlayer()
    {
        await Awaitable.WaitForSecondsAsync(1f);

        player.transform.position = playerStartPosition;
        player.GetComponent<Player>().health = 1f;
        player.gameObject.SetActive(true);

        player.GetComponent<Player>().StartCoroutine(
            player.GetComponent<Player>().InvulnerabilityFlash()
        );
    }

    private void Enemy_OnEnemyDied(Vector3 position, int score)
    {

        //ShowEffect(Color.orangeRed, position);
        TotalScore += score;
        ui.GetUiView<UiViewHUD>().UpdateScore(TotalScore);
    }

    private void PlayerController_OnPlayerDied(Vector3 position)
    {
        //ShowEffect(Color.orangeRed, position);

        if (Lives > 0)
        {
            Lives--;
            SpawnNewPlayer();
        }
        else
            GameOver();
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
        Lives++;
        ui.GetUiView<UiViewHUD>().UpdateLives(Lives);
        AudioManager.instance.PlaySFX(moreLivesSound);
    }
}