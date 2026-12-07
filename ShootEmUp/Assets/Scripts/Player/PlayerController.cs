
using UnityEngine;

public class PlayerController : SpaceObject
{
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 6f;

    private Vector2 moveInput;

    [Header("Weapon")]
    [SerializeField] private SOWeapon weaponSpecs;

    private Weapon currentWeapon;
    private float nextFireTime;
    private bool isFiring;
    private bool sineGoesLeft = true;

    [Header("Audio")]
    public AudioClip shootSound;
    public AudioClip weaponChangeSound;
    public AudioClip weaponUpgradeSound;

    private InputSystem_Actions controls;

    private void Awake()
    {
        controls = new InputSystem_Actions();

        controls.Player.Jump.started += OnFire;
        controls.Player.Jump.canceled += OnStopFire;

        InputController.Instance.OnFireDown += HandleFireInput;
        InputController.Instance.OnMove += HandleMoveInput;

        currentWeapon = new Weapon(weaponSpecs);
    }

    private void OnEnable()
    {
        controls.Enable();
    }

    private void OnDisable()
    {
        controls.Disable();
    }

    private void Update()
    {
        MovePlayer();

        if (isFiring)
        {
            FireWeapon();
        }
    }

    private void MovePlayer()
    {
        Vector3 movement = new Vector3(moveInput.x, moveInput.y, 0f);

        transform.position += movement * moveSpeed * Time.deltaTime;
    }

    private void HandleMoveInput(Vector2 direction)
    {
        moveInput = direction;
    }

    private void HandleFireInput(bool firing)
    {
        isFiring = firing;
    }

    private void OnFire(UnityEngine.InputSystem.InputAction.CallbackContext context)
    {
        isFiring = true;
    }

    private void OnStopFire(UnityEngine.InputSystem.InputAction.CallbackContext context)
    {
        isFiring = false;
    }

    private void FireWeapon()
    {
        if (Time.time < nextFireTime)
            return;

        nextFireTime = Time.time + 1f / currentWeapon.FireSpeed;

        AudioManager.instance.PlaySFX(shootSound);

        Bullet bullet = ApplicationController.Instance.ObjectPool.Get<Bullet>(
            weaponSpecs.bulletPrefab
        );

        float direction = sineGoesLeft ? 1f : -1f;

        bullet.transform.position = transform.position;
        bullet.BulletInit(currentWeapon.Damage, gameObject, direction);

        if (weaponSpecs.chosenWeaponStyle == SOWeapon.WeaponStyle.Sine)
        {
            sineGoesLeft = !sineGoesLeft;
        }
    }

    public void ChangeWeapon(SOWeapon newWeapon)
    {
        AudioManager.instance.PlaySFX(weaponChangeSound);

        weaponSpecs = newWeapon;
        currentWeapon = new Weapon(weaponSpecs);
    }

    public void UpgradeWeapon()
    {
        AudioManager.instance.PlaySFX(weaponUpgradeSound);

        currentWeapon.IncreaseLevel();

        Debug.Log("Weapon level increased to " + currentWeapon.CurrentLevel);
    }

    public bool CheckWeapon(SOWeapon newWeapon)
    {
        return newWeapon == weaponSpecs;
    }
}
