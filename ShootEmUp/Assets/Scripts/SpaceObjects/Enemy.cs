
using System.Threading;
using UnityEngine;

public class Enemy : SpaceObject
{
    [Header("Movement")]
    [SerializeField] private SOMovementParameters movementParameters;

    private float elapsedTime;
    private Vector2 startPosition;
    private Vector2 targetPosition;
    private float visibilityCheckTimer;

    [Header("Health")]
    [SerializeField] private float maxHealth = 2;
    public float health;

    [SerializeField] protected int damage = 1;

    [Header("Shooting")]
    public Bullet bulletPrefab;

    private CancellationTokenSource shootingCancellation;
    private float sineDirection = 1f;

    [Header("Effects")]
    public AudioClip dieSound;
    public GameObject explosionPrefab;
    public GameObject sineWeaponUpgradePrefab;
    public GameObject straightWeaponUpgradePrefab;
    public GameObject moreLivesUpgradePrefab;

    [Header("Score")]
    [SerializeField] private int scoreToGive = 1;

    public delegate void EnemyDiedHandler(Vector3 position, int score);
    public static event EnemyDiedHandler OnEnemyDied;

    private void Awake()
    {
        mainSpriteRenderer = GetComponent<SpriteRenderer>();
    }

    protected virtual void OnEnable()
    {
        startPosition = transform.position;
        health = maxHealth;

        shootingCancellation = new CancellationTokenSource();
        _ = EnemyShootingSequence(shootingCancellation.Token);
    }

    public virtual void EnemyInit()
    {
        startPosition = transform.position;
        sineDirection = Random.value < 0.5f ? -1f : 1f;
        health = maxHealth;
        elapsedTime = 0f;

        targetPosition = (Vector2)transform.position + Vector2.down * 3f;
    }

    private async Awaitable EnemyShootingSequence(CancellationToken token)
    {
        try
        {
            while (true)
            {
                await Awaitable.WaitForSecondsAsync(1f, token);

                if (!CanShoot())
                    continue;

                switch (movementParameters.Pattern)
                {
                    case SOMovementParameters.MovePattern.Straight:
                        ShootTowardsPlayer();
                        break;

                    case SOMovementParameters.MovePattern.Sine:
                    case SOMovementParameters.MovePattern.Target:
                    case SOMovementParameters.MovePattern.Hover:
                        Shoot();
                        break;
                }
            }
        }
        catch (System.OperationCanceledException)
        {
            // Shooting was cancelled
        }
    }

    protected virtual void Update()
    {
        CheckEnemyVisibility();
        UpdateMovement();
    }

    private void CheckEnemyVisibility()
    {
        visibilityCheckTimer += Time.deltaTime;

        if (visibilityCheckTimer >= 3f)
        {
            visibilityCheckTimer = 0f;
            CheckVisibilityInCamera();
        }
    }

    private void UpdateMovement()
    {
        Vector2 currentPosition = transform.position;

        switch (movementParameters.Pattern)
        {
            case SOMovementParameters.MovePattern.Straight:
                currentPosition = MovementPatterns.Straight(
                    currentPosition,
                    movementParameters,
                    Time.deltaTime
                );
                break;

            case SOMovementParameters.MovePattern.Sine:
                elapsedTime += Time.deltaTime;

                currentPosition = MovementPatterns.Sine(
                    startPosition,
                    movementParameters,
                    elapsedTime,
                    sineDirection
                );
                break;

            case SOMovementParameters.MovePattern.Target:
                elapsedTime += Time.deltaTime;

                currentPosition = MovementPatterns.MoveToTarget(
                    startPosition,
                    targetPosition,
                    elapsedTime,
                    movementParameters
                );

                if (elapsedTime >= movementParameters.duration)
                {
                    startPosition = currentPosition;
                    targetPosition = ApplicationController.Instance.player.transform.position;
                    elapsedTime = 0f;
                }
                break;

            case SOMovementParameters.MovePattern.Hover:
                elapsedTime += Time.deltaTime;

                currentPosition = MovementPatterns.MoveToTarget(
                    startPosition,
                    targetPosition,
                    elapsedTime,
                    movementParameters
                );
                break;
        }

        transform.position = currentPosition;
    }

    protected virtual void Shoot()
    {
        Bullet bullet = ApplicationController.Instance.ObjectPool
            .Get<Bullet>(bulletPrefab);

        bullet.BulletInit(damage, gameObject, sineDirection);
        bullet.transform.position = transform.position;
    }

    protected virtual void ShootTowardsPlayer()
    {
        Bullet bullet = ApplicationController.Instance.ObjectPool
            .Get<Bullet>(bulletPrefab);

        bullet.transform.position = transform.position;
        bullet.BulletInitTowardsPlayer(damage, gameObject);
    }

    public virtual void TakeDamage(float damage)
    {
        health -= damage;

        if (health <= 0)
            Die();
    }

    public virtual void Die()
    {
        Effect explosion = ApplicationController.Instance.ObjectPool
            .GetSpaceObjectOfColor<Effect>(Color.orangeRed);

        if (explosion != null)
        {
            explosion.transform.position = transform.position;

            explosion.spriteAnimator.Play(
                true,
                () => ApplicationController.Instance.ObjectPool.Return(explosion)
            );
        }
        else
        {
            Debug.LogError("Could not find an Effect prefab with the requested color!");
        }

        AudioManager.instance.PlaySFX(dieSound);

        OnEnemyDied?.Invoke(transform.position, scoreToGive);

        ReturnEnemy();

        Instantiate(explosionPrefab, transform.position, Quaternion.identity);

        DropUpgrade();
    }

    private void DropUpgrade()
    {
        int dropChance = Random.Range(0, 10);

        if (dropChance == 2)
        {
            Instantiate(straightWeaponUpgradePrefab, transform.position, Quaternion.identity);
        }
        else if (dropChance == 3)
        {
            Instantiate(sineWeaponUpgradePrefab, transform.position, Quaternion.identity);
        }
        else if (dropChance == 4)
        {
            Instantiate(moreLivesUpgradePrefab, transform.position, Quaternion.identity);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            collision.gameObject.GetComponent<Player>().TakeDamage(damage);
        }
    }

    protected void CheckVisibilityInCamera()
    {
        if (!CameraHelper.SpriteBoundsInCameraView(mainSpriteRenderer, Camera.main))
        {
            ReturnEnemy();
        }
    }

    protected virtual void OnDisable()
    {
        if (shootingCancellation != null)
        {
            shootingCancellation.Cancel();
            shootingCancellation.Dispose();
            shootingCancellation = null;
        }
    }

    private void ReturnEnemy()
    {
        ApplicationController.Instance.ObjectPool.Return(this);
        health = maxHealth;
    }

    protected virtual bool CanShoot()
    {
        return true;
    }
}
