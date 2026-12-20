using UnityEngine;
using UnityEngine.SceneManagement;

public class ButtonOption : MonoBehaviour
{
    public void PlayGame()
    {
        SceneManager.LoadScene("TrackSelect");
    }

    public void MainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }

    public void Track01()
    {
        SceneManager.LoadScene("SampleScene");
    }

    public void Track02()
    {
        SceneManager.LoadScene("SampleScene002");
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}