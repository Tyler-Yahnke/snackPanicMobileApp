using UnityEngine;

public class CharacterUI : MonoBehaviour

{
    public GameObject characterPanel;

    public void OpenPanel()
    {
        characterPanel.SetActive(true);
    }

    public void ClosePanel()
    {
        characterPanel.SetActive(false);
    }

    public void SelectAndClose(int index)
    {
        CharacterManager.Instance.SelectCharacter(index);
        characterPanel.SetActive(false);
    }
}