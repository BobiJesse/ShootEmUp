using UnityEngine;
using System.Collections;
using UnityEngine.InputSystem;

public class Player : SpaceObject
{
    public float health = 1;

    public AudioClip deathSound;

    public GameObject explosionPrefab;

    public delegate void PlayerDiedHandler(Vector3 position);
    public static event PlayerDiedHandler OnPlayerDied;

    [Header("Respawn Protection")]
    public float invulnerabilityDuration = 2f;
    public float flashInterval = 0.15f;

    private bool isInvulnerable = false;
    private SpriteRenderer[] spriteRenderers;

    private void Awake()
    {
        spriteRenderers = GetComponentsInChildren<SpriteRenderer>();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void TakeDamage(float damage)
    {
        if (isInvulnerable)
            return;

        health -= damage;

        if (health <= 0)
        {
            //game over
            Debug.Log("Game Over");
            Die();
        }
    }

    //public void Die()
    //{
    //    AudioManager.instance.PlaySFX(deathSound);
    //    Instantiate(explosionPrefab, transform.position, Quaternion.identity);
    //    Destroy(gameObject);
    //}

    public void Die()
    {
        OnPlayerDied?.Invoke(transform.position);

        AudioManager.instance.PlaySFX(deathSound);
        Instantiate(explosionPrefab, transform.position, Quaternion.identity);

        gameObject.SetActive(false);
    }

    public IEnumerator InvulnerabilityFlash()
    {
        isInvulnerable = true;

        float elapsedTime = 0f;

        while (elapsedTime < invulnerabilityDuration)
        {
            foreach (SpriteRenderer sr in spriteRenderers)
            {
                sr.enabled = !sr.enabled;
            }

            yield return new WaitForSeconds(flashInterval);
            elapsedTime += flashInterval;
        }

        foreach (SpriteRenderer sr in spriteRenderers)
        {
            sr.enabled = true;
        }

        isInvulnerable = false;
    }
}
