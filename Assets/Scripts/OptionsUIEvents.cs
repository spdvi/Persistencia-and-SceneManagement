using UnityEngine;
using UnityEngine.SceneManagement;

public class OptionsUIEvents : MonoBehaviour
{
    public void OnMainMenuButtonClicked()
    {
        SceneManager.LoadSceneAsync("MainMenu");
    }
}
