using UnityEngine;
using UnityEngine.InputSystem;

public class InputController : SingletonMono<InputController>
{
    public delegate void MoveHandler(Vector2 direction);
    public delegate void ButtonFireDownHandler(bool down);
    public delegate void ButtonPausePressedHandler();

    public event MoveHandler OnMove;
    public event ButtonFireDownHandler OnFireDown;
    public event ButtonPausePressedHandler OnPausePressed;

    private InputSystem_Actions controls;

    private void Start()
    {
        controls = new InputSystem_Actions();

        controls.Player.Move.performed += MovePerformed;
        controls.Player.Move.canceled += MoveCanceled;

        //controls.Player.Attack.started += FireStarted;
        //controls.Player.Attack.canceled += FireStopped;

        controls.Player.Pause.performed += PausePerformed;

        controls.Enable();
    }

    private void MovePerformed(InputAction.CallbackContext ctx)
    {
        OnMove?.Invoke(ctx.ReadValue<Vector2>());
    }

    private void MoveCanceled(InputAction.CallbackContext ctx)
    {
        OnMove?.Invoke(Vector2.zero);
    }

    private void FireStarted(InputAction.CallbackContext ctx)
    {
        OnFireDown?.Invoke(true);
    }

    private void FireStopped(InputAction.CallbackContext ctx)
    {
        OnFireDown?.Invoke(false);
    }

    private void PausePerformed(InputAction.CallbackContext ctx)
    {
        OnPausePressed?.Invoke();
    }

    public void SetGameplayInput(bool enabled)
    {
        if (enabled)
        {
            controls.Player.Move.Enable();
            controls.Player.Attack.Enable();
        }
        else
        {
            controls.Player.Attack.Disable();
            controls.Player.Move.Disable();
            OnMove?.Invoke(Vector2.zero);
        }
    }

    protected override void OnDestroy()
    {
        if (controls != null)
        {
            controls.Disable();
            controls.Dispose();
        }

        base.OnDestroy();
    }
}
