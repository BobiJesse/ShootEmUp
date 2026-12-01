using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UiViewGameOver : UiView
{
    public Button ButtonMainMenu;
    public TextMeshProUGUI scoreText;

    protected override void Awake()
    {
        base.Awake();

        ButtonMainMenu.onClick.AddListener(HandleMainMenuButton);
    }

    private void OnEnable()
    {
        scoreText.text = "Score: " + ApplicationController.Instance.TotalScore;
    }

    private void HandleMainMenuButton()
    {
        Debug.Log("Return to Main Menu");
        Hide();
        ApplicationController.Instance.ReturnToMainMenu();
    }
}
