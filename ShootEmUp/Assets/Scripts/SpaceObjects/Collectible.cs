
using UnityEngine;

public class Collectible : SpaceObject
{
    [Header("Visuals")]
    private SpriteRenderer spriteRenderer;

    [Header("Collectible Settings")]
    [SerializeField] private SOWeapon weaponToGive;
    [SerializeField] private float fallSpeed = 1f;
    [SerializeField] private float lifeTime = 10f;

    [Header("Audio")]
    public AudioClip pickUpSound;

    public enum CollectibleType
    {
        coin,
        health,
        upgrade,
        straightWeapon,
        sineWeapon
    }

    [SerializeField] private CollectibleType chosenType;

    private float lifeTimer;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void Start()
    {
        if (chosenType == CollectibleType.coin)
        {
            spriteRenderer.color = Color.yellow;
        }
    }

    private void Update()
    {
        // Move the collectible downwards
        transform.position += Vector3.down * fallSpeed * Time.deltaTime;

        // Destroy the collectible after its lifetime
        lifeTimer += Time.deltaTime;

        if (lifeTimer >= lifeTime)
        {
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag("Player"))
            return;

        PlayerController player = collision.GetComponent<PlayerController>();

        if (player == null)
            return;

        Destroy(gameObject);

        switch (chosenType)
        {
            case CollectibleType.coin:
                break;

            case CollectibleType.health:
                ApplicationController.Instance.AddLives();
                AudioManager.instance.PlaySFX(pickUpSound);
                break;

            case CollectibleType.straightWeapon:
            case CollectibleType.sineWeapon:
                if (player.CheckWeapon(weaponToGive))
                    player.UpgradeWeapon();
                else
                    player.ChangeWeapon(weaponToGive);
                break;
        }
    }
}
