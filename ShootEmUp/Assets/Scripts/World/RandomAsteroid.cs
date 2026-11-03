using UnityEngine;

public class RandomAsteroid : MonoBehaviour
{
    [SerializeField] private Sprite[] asteroidSprites;

    private SpriteRenderer spriteRenderer;

    public float moveSpeed = 1f;
    //public float scrollSpeed = 1f;

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();

        float randomRotation = Random.Range(0f, 360f);
        transform.rotation = Quaternion.Euler(0f, 0f, randomRotation);

        float randomScale = Random.Range(0, 5f);
        transform.localScale = new Vector3(randomScale, randomScale, randomScale);
        moveSpeed = 1.5f - (randomScale / 5);

        int randomSprite = Random.Range(0, asteroidSprites.Length);
        spriteRenderer.sprite = asteroidSprites[randomSprite];
    }

    private void Update()
    {
        //transform.Translate(Vector3.down * scrollSpeed * Time.deltaTime);
        transform.Translate(Vector3.down * moveSpeed * Time.deltaTime, Space.World);
        transform.Rotate(0, 0, 0.001f);
    }
}
