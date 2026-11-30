using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverUIEvents : MonoBehaviour
{
    public TextMeshProUGUI txtPlayerName;

    private void Start()
    {
        txtPlayerName.text = "Good bye: " + PlayerData.Name + "Age: " + PlayerData.Age;
    }
    
    
    public void OnMainMenuButtonClicked()
    {
        SceneManager.LoadSceneAsync("MainMenu");
    }
    
    public void ExitGame()
    {
        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #else
        Application.Quit();
        #endif
    }
}
