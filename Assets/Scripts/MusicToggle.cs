using UnityEngine;

public class MusicToggle : MonoBehaviour
{
    public AudioSource LevelMusic;
    public KeyCode ToggleKey = KeyCode.M;

    void Update()
    {
        if (Input.GetKeyDown(ToggleKey) && LevelMusic != null)
        {
            LevelMusic.mute = !LevelMusic.mute;
        }
    }
}