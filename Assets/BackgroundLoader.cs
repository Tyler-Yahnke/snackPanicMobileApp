using UnityEngine;

public class BackgroundLoader : MonoBehaviour
{
    public SpriteRenderer background1;
    public SpriteRenderer background2;

    void Start()
    {
        Sprite theme = themeManager.Instance.GetTheme();

        if (theme == null)
        {
            Debug.LogError("Theme is NULL");
            return;
        }

        background1.sprite = theme;
        background2.sprite = theme;

        Debug.Log("Theme applied to both backgrounds");
    }
}
