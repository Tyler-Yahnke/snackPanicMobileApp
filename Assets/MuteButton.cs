using UnityEngine;

public class MuteButton : MonoBehaviour
{
    public void ToggleMute()
    {
        AudioManager.Instance.ToggleMute();
    }
}