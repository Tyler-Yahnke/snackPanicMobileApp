using UnityEngine;

public class PlayerCharacterLoader : MonoBehaviour
{
    void Start()
    {
        GetComponent<SpriteRenderer>().sprite =
            CharacterManager.Instance.GetSelectedCharacter();
    }
}