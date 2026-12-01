using System.Threading;
using UnityEngine;

public class BossEnemy : Enemy
{
    [Header("Boss Movement")]
    [SerializeField] private float enterSpeed = 2f;
    [SerializeField] private float horizontalSpeed = 3f;
    [SerializeField] private float leftLimit = -7f;
    [SerializeField] private float rightLimit = 7f;
    [SerializeField] private float stopPositionY = 3f;

    [Header("Boss Attack")]
    [SerializeField] private float bossAttackInterval = 3f;
    [SerializeField] private int fanBulletCount = 5;
    [SerializeField] private float fanSpread = 60f;

    private bool hasEntered = false;
    private float movementTime = 0f;

    private CancellationTokenSource bossAttackCancellation;

    public override void EnemyInit()
    {
        base.EnemyInit();

        hasEntered = false;
        movementTime = 0f;

        bossAttackCancellation = new CancellationTokenSource();
        _ = BossAttackSequence(bossAttackCancellation.Token);
    }

    protected override void Update()
    {
        if (!hasEntered)
        {
            transform.position += Vector3.down * enterSpeed * Time.deltaTime;

            if (transform.position.y <= stopPositionY)
                hasEntered = true;
        }
        else
        {
            movementTime += horizontalSpeed * Time.deltaTime;

            float newX = Mathf.Lerp(
                leftLimit,
                rightLimit,
                Mathf.PingPong(movementTime, 1f)
            );

            transform.position = new Vector3(
                newX,
                stopPositionY,
                transform.position.z
            );
        }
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
            // Boss attack was cancelled.
        }
    }

    private void BossAttack()
    {
        float startAngle = -fanSpread / 2f;

        for (int i = 0; i < fanBulletCount; i++)
        {
            float angle = startAngle +
                (fanSpread / (fanBulletCount - 1)) * i;

            Bullet bullet = ApplicationController.Instance.ObjectPool
                .Get<Bullet>(bulletPrefab);

            bullet.transform.position = transform.position;

            bullet.BulletInit(damage, gameObject, angle);
        }
    }

    protected override void OnDisable()
    {
        if (bossAttackCancellation != null)
        {
            bossAttackCancellation.Cancel();
            bossAttackCancellation.Dispose();
            bossAttackCancellation = null;
        }
    }
}