using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelManager : MonoBehaviour
{
    private bool level1bLoaded = false;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
        SceneManager.sceneUnloaded += OnSceneUnloaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode sceneMode)
    {
        Debug.Log("" + scene.name + " loaded in mode "  + sceneMode);
        level1bLoaded = true;
        if (SceneManager.GetActiveScene().name == "Level1")
        {
            SceneManager.SetActiveScene(SceneManager.GetSceneByName("Level1b"));
            // Instantiate... en Level1b
                
        }
    }

    private void OnSceneUnloaded(Scene scene)
    {
        Debug.Log("" + scene.name + " unloaded in mode "  + scene);
        level1bLoaded = false;
        if (SceneManager.GetActiveScene().name == "Level1b")
        {
            SceneManager.SetActiveScene(SceneManager.GetSceneByName("Level1"));
            // Instantiate... en Level1
                
        }
    }
    
    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        SceneManager.sceneUnloaded -= OnSceneUnloaded;
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.L))
        {
            if (!level1bLoaded )
            {
                SceneManager.LoadSceneAsync("Level1b", LoadSceneMode.Additive);
            }
        }

        if (Input.GetKeyDown(KeyCode.U))
        {
            if (level1bLoaded)
            {
                SceneManager.UnloadSceneAsync("Level1b");
            }
        }
    }
}
