using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.IO;

public class MainMenu : MonoBehaviour
{

    public SettingsMenu settings;


    private void Start()
    {
        settings.LoadSettings();
    }



    public void PlayGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }

    public void QuitGame()
    {
        Application.Quit();
        Debug.Log("quit");
    }

    public void NewGame()
    {
        File.Delete(Application.persistentDataPath + "/player.xdd");
    }

    public void HideCursor()
    {
        Cursor.visible = false;
    }
}
