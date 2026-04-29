using UnityEngine;
using UnityEngine.UI;

public class themeManager : MonoBehaviour
{
    public static themeManager Instance;

    public Sprite lollipop;
    public Sprite space;
    public Sprite dino;

    private int selectedTheme = 0; // 0 = lollipop (default)

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }

        selectedTheme = PlayerPrefs.GetInt("Theme", 0);
    }

    public void SelectTheme(int index)
    {
        selectedTheme = index;
        Debug.Log("Theme Selected");

        PlayerPrefs.SetInt("Theme", index);
        PlayerPrefs.Save();
    }

    public Sprite GetTheme()
    {
        switch (selectedTheme)
        {
            case 1: return space;
            case 2: return dino;
            default: return lollipop;
        }
    }
}