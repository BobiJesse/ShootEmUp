
using System.Collections;
using UnityEngine;

public class Player : SpaceObject
{
    [Header("Player Settings")]
    [SerializeField] private float health = 1f;

    public float Health
    {
        get { return health; }
        set { health = value; }
    }

    [Header("Death Settings")]
    [SerializeField] private AudioClip deathSound;
    [SerializeField] private GameObject explosionPrefab;

    [Header("Respawn Protection")]
    [SerializeField] private float invulnerabilityDuration = 2f;
    [SerializeField] private float flashInterval = 0.15f;

    private bool isInvulnerable = false;
    private SpriteRenderer[] spriteRenderers;

    public delegate void PlayerDiedHandler(Vector3 position);
    public static event PlayerDiedHandler OnPlayerDied;

    private void Awake()
    {
        spriteRenderers = GetComponentsInChildren<SpriteRenderer>();
    }

    public void TakeDamage(float damage)
    {
        if (isInvulnerable)
            return;

        health -= damage;

        if (health <= 0f)
        {
            Die();
        }
    }

    public void Die()
    {
        OnPlayerDied?.Invoke(transform.position);

        AudioManager.instance.PlaySFX(deathSound);

        Instantiate(
            explosionPrefab,
            transform.position,
            Quaternion.identity
        );

        gameObject.SetActive(false);
    }

    public IEnumerator InvulnerabilityFlash()
    {
        isInvulnerable = true;

        float elapsedTime = 0f;
        bool spritesVisible = true;

        while (elapsedTime < invulnerabilityDuration)
        {
            spritesVisible = !spritesVisible;

            foreach (SpriteRenderer sprite in spriteRenderers)
            {
                sprite.enabled = spritesVisible;
            }

            yield return new WaitForSeconds(flashInterval);

            elapsedTime += flashInterval;
        }

        foreach (SpriteRenderer sprite in spriteRenderers)
        {
            sprite.enabled = true;
        }

        isInvulnerable = false;
    }
}
