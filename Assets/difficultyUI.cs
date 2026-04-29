using UnityEngine;

public class difficultyUI : MonoBehaviour
{
    public GameObject DifficultyPanel;
    public DifficultySelector difficultySelector;

    public void OpenPanel()
    {
        DifficultyPanel.SetActive(true);
    }

    public void ClosePanel()
    {
        DifficultyPanel.SetActive(false);
    }

    public void SelectAndClose(int index)
    {
        difficultySelector.SelectDifficulty(index); 
        DifficultyPanel.SetActive(false);
    }
}