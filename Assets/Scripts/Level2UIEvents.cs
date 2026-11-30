using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Level2UIEvents : MonoBehaviour
{
    public TextMeshProUGUI txtPlayerName;

    private void Start()
    {
        txtPlayerName.text = "Welcome " + PlayerData.Name;
    }
    
    
    public void OnMainMenuButtonClicked()
    {
        SceneManager.LoadSceneAsync("MainMenu");
    }

    public void OnGameOverButtonClicked()
    {
        SceneManager.LoadSceneAsync("GameOver");
    }
}
