using UnityEngine;
using UnityEngine.UI;

public class DifficultySelector : MonoBehaviour
{
    public Button easyButton;
    public Button mediumButton;
    public Button hardButton;

    public Image easyImage;
    public Image mediumImage;
    public Image hardImage;

    public static int selectedDifficulty = 1; // default = Medium

    void Start()
    {
        SelectDifficulty(1);
    }

    public void SelectDifficulty(int difficulty)
    {
        selectedDifficulty = difficulty;

        ResetButton(easyButton, easyImage);
        ResetButton(mediumButton, mediumImage);
        ResetButton(hardButton, hardImage);

        if (difficulty == 0)
            HighlightButton(easyButton, easyImage);
        else if (difficulty == 1)
            HighlightButton(mediumButton, mediumImage);
        else
            HighlightButton(hardButton, hardImage);
    }

    void HighlightButton(Button btn, Image img)
    {
        btn.transform.localScale = Vector3.one * 1.15f;
        img.color = Color.white;
    }

    void ResetButton(Button btn, Image img)
    {
        btn.transform.localScale = Vector3.one;
        img.color = new Color(1f, 1f, 1f, 0.6f);
    }

}