using System;
using System.IO;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Newtonsoft.Json;

public class MainMenuEvents : MonoBehaviour
{
    public TMP_InputField txtPlayerName;
    public TMP_InputField txtPlayerAge;
    public Toggle rememberMe;
    
    private string SaveFilePath => Path.Combine(Application.persistentDataPath, "savedata.json");
    
    private void Start()
    {
        // if (PlayerPrefs.HasKey("Name"))
        // {
        //     PlayerData.Name = PlayerPrefs.GetString("Name");
        //     txtPlayerName.text = PlayerData.Name;
        // }
        //
        // if (PlayerPrefs.HasKey("Age"))
        // {
        //     PlayerData.Age = PlayerPrefs.GetInt("Age");
        //     txtPlayerAge.text = PlayerData.Age.ToString();
        // }
        PlayerDataJsonDto playerData = LoadPlayerData();
        if (playerData.PlayerName != "")
        {
            txtPlayerName.text = playerData.PlayerName;
            txtPlayerAge.text = playerData.PlayerAge.ToString();
        }
        
    }

    public void OnOptionsButtonClicked()
    {
        SceneManager.LoadSceneAsync("Options");
    }

    public void OnPlayButtonClicked()
    {
        SceneManager.LoadSceneAsync("Level1");
    }
    
    public void OnSaveButtonClicked()
    {
        PlayerData.Name = txtPlayerName.text;
        PlayerData.Age = int.Parse(txtPlayerAge.text);
        if (rememberMe.isOn)
        {
            // PlayerPrefs.SetString("Name", txtPlayerName.text);
            // PlayerPrefs.SetInt("Age", int.Parse(txtPlayerAge.text));
            // PlayerPrefs.Save();
            PlayerDataJsonDto data = new PlayerDataJsonDto();
            data.PlayerName = txtPlayerName.text;
            data.PlayerAge = int.Parse(txtPlayerAge.text);
            SavePlayerData(data);
        }
    }

    public void OnForgetMeButtonClicked()
    {
        //PlayerPrefs.DeleteAll();
        //PlayerPrefs.Save();
        if (File.Exists(SaveFilePath))
        {
            File.Delete(SaveFilePath);
        }
        txtPlayerName.text = "";
        txtPlayerAge.text = "";
        PlayerData.Name = "";
        PlayerData.Age = 0;
    }
    
    
    private void SavePlayerData(PlayerDataJsonDto data)
    {
        //Formatting.Indented makes the JSON readable; use Formatting.None for smaller file sizes
        string json = JsonConvert.SerializeObject(data, Formatting.Indented);
        
        File.WriteAllText(SaveFilePath, json);
        Debug.Log($"Saved file to: {SaveFilePath}");
    }
    
    public PlayerDataJsonDto LoadPlayerData()
    {
        if (!File.Exists(SaveFilePath))
        {
            Debug.LogWarning("Save file not found, returning default data.");
            return new ();
        }

        string json = File.ReadAllText(SaveFilePath);
        return JsonConvert.DeserializeObject<PlayerDataJsonDto>(json);
    }
}
