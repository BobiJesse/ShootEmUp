using System.Threading;
using UnityEngine;

public class BossEnemy : Enemy
{
    [Header("Boss Movement")]
    [SerializeField] private float enterSpeed = 2f;
    [SerializeField] private float horizontalSpeed = 1f;
    [SerializeField] private float leftLimit = -7f;
    [SerializeField] private float rightLimit = 7f;
    [SerializeField] private float stopPositionY = 3f;

    [Header("Boss Attack")]
    [SerializeField] private float bossAttackInterval = 3f;
    [SerializeField] private int fanBulletCount = 5;
    [SerializeField] private float fanSpread = 60f;

    private bool hasReachedEntryPosition = false;
    private float movementDirection = 1f;

    private CancellationTokenSource bossAttackCancellation;

    public override void EnemyInit()
    {
        base.EnemyInit();

        hasReachedEntryPosition = false;
        movementDirection = 1f;
    }

    protected override void Update()
    {
        if (!hasReachedEntryPosition)
        {
            EnterArena();
        }
        else
        {
            MoveHorizontally();
        }
    }

    private void EnterArena()
    {
        transform.position += Vector3.down * enterSpeed * Time.deltaTime;

        if (transform.position.y <= stopPositionY)
        {
            Vector3 position = transform.position;
            position.y = stopPositionY;
            transform.position = position;

            hasReachedEntryPosition = true;

            StartBossAttacks();
        }
    }

    private void MoveHorizontally()
    {
        float newX = transform.position.x +
            horizontalSpeed * movementDirection * Time.deltaTime;

        if (newX >= rightLimit)
        {
            newX = rightLimit;
            movementDirection = -1f;
        }
        else if (newX <= leftLimit)
        {
            newX = leftLimit;
            movementDirection = 1f;
        }

        transform.position = new Vector3(
            newX,
            stopPositionY,
            transform.position.z
        );
    }

    private void StartBossAttacks()
    {
        bossAttackCancellation = new CancellationTokenSource();

        _ = BossAttackSequence(bossAttackCancellation.Token);
    }

    private async Awaitable BossAttackSequence(CancellationToken token)
    {
        try
        {
            while (true)
            {
                await Awaitable.WaitForSecondsAsync(bossAttackInterval, token);

                BossAttack();
            }
        }
        catch (System.OperationCanceledException)
        {
            // Boss attack cancelled
        }
    }

    protected override void Shoot()
    {
        ShootTowardsPlayer();
    }

    private void BossAttack()
    {
        if (fanBulletCount <= 0)
            return;

        float startAngle = -fanSpread / 2f;
        float angleStep = fanBulletCount > 1
            ? fanSpread / (fanBulletCount - 1)
            : 0f;

        for (int i = 0; i < fanBulletCount; i++)
        {
            float angle = fanBulletCount > 1
                ? startAngle + angleStep * i
                : 0f;

            Bullet bullet = ApplicationController.Instance.ObjectPool
                .Get<Bullet>(bulletPrefab);

            bullet.transform.position = transform.position;
            bullet.BulletInitInDirection(damage, gameObject, angle);
        }
    }

    protected override bool CanShoot()
    {
        return hasReachedEntryPosition;
    }

    protected override void OnDisable()
    {
        base.OnDisable();

        if (bossAttackCancellation != null)
        {
            bossAttackCancellation.Cancel();
            bossAttackCancellation.Dispose();
            bossAttackCancellation = null;
        }
    }
}
