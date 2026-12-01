using UnityEngine;
using UnityEngine.InputSystem;

public class Player : SpaceObject
{
    public float health = 1;

    public AudioClip deathSound;

    public GameObject explosionPrefab;

    public delegate void PlayerDiedHandler(Vector3 position);
    public static event PlayerDiedHandler OnPlayerDied;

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
        Destroy(gameObject);
    }
}
