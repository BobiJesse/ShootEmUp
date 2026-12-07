
using UnityEngine;

public class Bullet : SpaceObject
{
    [Header("Movement Settings")]
    [SerializeField] private SOMovementParameters movementParameters;

    private float elapsedTime;
    private Vector2 startPosition;
    private Vector2 targetPosition;
    private Vector2 bulletDirection;

    private float sineDirection = 1f;

    private bool moveTowardsPlayer;
    private bool useCustomDirection;

    [Header("Bullet Settings")]
    [SerializeField] private string tagNameForHit;
    public float damage = 1f;
    public GameObject bulletOwner;

    [Header("Lifetime Settings")]
    [SerializeField] private float lifetime = 3f;

    private float lifetimeTimer;

    private void Awake()
    {
        mainSpriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void Update()
    {
        lifetimeTimer += Time.deltaTime;

        if (lifetimeTimer >= lifetime)
        {
            lifetimeTimer = 0f;
            CheckVisibilityInCamera();

            if (!gameObject.activeInHierarchy)
                return;
        }

        // Handle bullets with a fixed direction
        if (moveTowardsPlayer || useCustomDirection)
        {
            MoveInDirection();
            return;
        }

        UpdateMovementPattern();
    }

    private void MoveInDirection()
    {
        transform.position += (Vector3)(
            bulletDirection * movementParameters.speed * Time.deltaTime
        );
    }

    private void UpdateMovementPattern()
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
                break;
        }

        transform.position = currentPosition;
    }

    public void BulletInit(float weaponDamage, GameObject owner, float direction)
    {
        ResetBullet(weaponDamage, owner);

        moveTowardsPlayer = false;
        useCustomDirection = false;

        startPosition = transform.position;
        targetPosition = ApplicationController.Instance.player.transform.position;

        sineDirection = direction;
    }

    public void BulletInitInDirection(float bulletDamage, GameObject owner, float angle)
    {
        ResetBullet(bulletDamage, owner);

        moveTowardsPlayer = false;
        useCustomDirection = true;

        float radians = angle * Mathf.Deg2Rad;

        bulletDirection = new Vector2(
            Mathf.Sin(radians),
            -Mathf.Cos(radians)
        );
    }

    public void BulletInitTowardsPlayer(float bulletDamage, GameObject owner)
    {
        ResetBullet(bulletDamage, owner);

        Vector2 playerPosition = ApplicationController.Instance.player.transform.position;
        Vector2 bulletPosition = transform.position;

        bulletDirection = (playerPosition - bulletPosition).normalized;

        moveTowardsPlayer = true;
        useCustomDirection = false;
    }

    private void ResetBullet(float bulletDamage, GameObject owner)
    {
        damage = bulletDamage;
        bulletOwner = owner;

        elapsedTime = 0f;
        lifetimeTimer = 0f;

        bulletDirection = Vector2.zero;

        moveTowardsPlayer = false;
        useCustomDirection = false;
    }

    private void CheckVisibilityInCamera()
    {
        if (!CameraHelper.SpriteBoundsInCameraView(mainSpriteRenderer, Camera.main))
        {
            ReturnBullet();
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag(tagNameForHit))
            return;

        if (collision.TryGetComponent<Enemy>(out Enemy enemy))
        {
            enemy.TakeDamage(damage);
            ReturnBullet();
        }
        else if (collision.TryGetComponent<Player>(out Player player))
        {
            player.TakeDamage(damage);
            ReturnBullet();
        }
    }

    private void ReturnBullet()
    {
        moveTowardsPlayer = false;
        useCustomDirection = false;

        bulletOwner = null;
        damage = 1f;

        bulletDirection = Vector2.zero;
        elapsedTime = 0f;
        lifetimeTimer = 0f;

        ApplicationController.Instance.ObjectPool.Return(this);
    }
}
