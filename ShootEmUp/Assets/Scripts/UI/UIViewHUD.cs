using TMPro;
using UnityEngine;

public class UiViewHUD : UiView
{
    //[Header("Main Menu Buttons")]
    public TMP_Text TextScore;
    public TMP_Text TextWave;
    public RectTransform LivesParent;
    protected override void Awake()
    {
        base.Awake();
        TextWave.gameObject.SetActive(false);
    }

    public void UpdateScore(int totalScore)
    {
        TextScore.text = totalScore.ToString("0000000");
    }
    public void UpdateLives(int amount)
    {
        for (int i = 0; i < LivesParent.childCount; i++)
        {
            LivesParent.GetChild(i).gameObject.SetActive(i < amount);
        }
    }
}
