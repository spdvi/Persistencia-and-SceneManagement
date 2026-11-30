using System;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Level1UIEvents : MonoBehaviour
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

    public void OnLevel2ButtonClicked()
    {
        SceneManager.LoadSceneAsync("Level2");
    }
}
