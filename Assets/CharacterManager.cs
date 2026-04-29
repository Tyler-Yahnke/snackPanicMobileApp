using UnityEngine;
using UnityEngine.UI;

public class CharacterManager : MonoBehaviour
{
    public static CharacterManager Instance;

    public Sprite margot;
    public Sprite nixon;
    public Sprite chase;
    public Sprite maddi;
    public Sprite cam;

    private int selectedIndex = 0; // 0 = Margot (default)

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        selectedIndex = PlayerPrefs.GetInt("Character", 0);
    }

    public void SelectCharacter(int index)
    {
        selectedIndex = index;
        Debug.Log("Character Selected");

        PlayerPrefs.SetInt("Character", index);
        PlayerPrefs.Save();
    }

    public Sprite GetSelectedCharacter()
    {
        switch (selectedIndex)
        {
            case 1: return nixon;
            case 2: return chase;
            case 3: return maddi;
            case 4: return cam;
            default: return margot;
        }
    }
}