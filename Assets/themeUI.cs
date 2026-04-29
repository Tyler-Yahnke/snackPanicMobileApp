using UnityEngine;

public class themeUI : MonoBehaviour

{
    public GameObject ThemePanel;

    public void OpenPanel()
    {
        ThemePanel.SetActive(true);
    }

    public void ClosePanel()
    {
        ThemePanel.SetActive(false);
    }

    public void SelectAndClose(int index)
    {
        themeManager.Instance.SelectTheme(index);
        ThemePanel.SetActive(false);
    }
}