using UnityEngine;

public class Effect : SpaceObject
{
    [HideInInspector]
    public SimpleSpriteAnimator spriteAnimator;

    protected virtual void Awake()
    {
        spriteAnimator = GetComponentInChildren<SimpleSpriteAnimator>();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
