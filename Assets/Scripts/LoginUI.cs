using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LoginUI : MonoBehaviour
{
    public InputField usernameInput;
    public InputField passwordInput;
    public Text statusText;

    public void OnLoginClicked()
    {
        if (DatabaseManager.Instance == null)
        {
            statusText.text = "Database not initialized.";
            return;
        }

        if (DatabaseManager.Instance.Login(usernameInput.text, passwordInput.text, out string error))
        {
            statusText.text = "";
            SceneManager.LoadScene("MainMenu");
        }
        else
        {
            statusText.text = error;
        }
    }

    public void OnRegisterClicked()
    {
        if (DatabaseManager.Instance == null)
        {
            statusText.text = "Database not initialized.";
            return;
        }

        if (DatabaseManager.Instance.Register(usernameInput.text, passwordInput.text, out string error))
        {
            statusText.text = "";
            SceneManager.LoadScene("MainMenu");
        }
        else
        {
            statusText.text = error;
        }
    }
}