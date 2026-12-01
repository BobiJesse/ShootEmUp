using UnityEngine;
using UnityEngine.UI;

public class UiViewPauseMenu : UiView
{
    public Button ButtonMainMenu;
    public Button ButtonResume;

    protected override void Awake()
    {
        base.Awake();

        ButtonMainMenu.onClick.AddListener(HandleMainMenuButton);
        ButtonResume.onClick.AddListener(HandleResumeButton);
    }

    private void HandleMainMenuButton()
    {
        Debug.Log("Return to Main Menu");
        Hide();
        ApplicationController.Instance.ReturnToMainMenu();
    }

    private void HandleResumeButton()
    {
        Debug.Log("Resume Game");
        Hide();
        ApplicationController.Instance.TogglePauseGame();
    }
}
