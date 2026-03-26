using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using Cinemachine;

public class PauseMenu : MonoBehaviour
{
    //Checking if game is paused
    public static bool GameIsPaused = false;

    //Defining Menu, HUD and player
    public GameObject pauseMenuUI;
    public Canvas hud;
    public Player player;

    //Inventory
    public InventoryManager inventory;
    public static bool InventoryOpen=false;
    public GameObject inventoryUI;

    //Settings menu
    public SettingsMenu settingsMenu;
    public GameObject pauseMenuMain;
    public GameObject settingsMenuUI;

    //Stopping audio from playin
    public AudioSource footstepSound;

    //Cinemachine cameras
    public CinemachineVirtualCamera mapCam;  

    // Update is called once per frame
    void Update()
    {
        //Closing/opening by clicking escape
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (GameIsPaused && !settingsMenuUI.activeSelf && !player.mapCameraActive && !RaycastScript.Instance.gameFinished)
            {
                Resume();
                Cursor.visible = false;
            }
            else if(GameIsPaused && settingsMenuUI.activeSelf)
            {
                Back();
            }
            else if(!GameIsPaused && InventoryOpen)
            {
                CloseInventory();
            }
            else if (!GameIsPaused && !InventoryOpen && player.mapCameraActive)
            {
                mapCam.Priority = 0;
                player.mapCameraActive = false;
                StartCoroutine(Timer());
            }
            else
            {
                Pause();
                Cursor.visible = true;
            }
        }

        //Opening inventory when I is pressed
        if (Input.GetKeyDown(KeyCode.I))
        {
            if(!GameIsPaused && !InventoryOpen && !player.mapCameraActive && !RaycastScript.Instance.gameFinished && player.tutorialSeen)
            {
                OpenInventory();
                Cursor.visible = true;
            }
            else if (!GameIsPaused && InventoryOpen && !player.mapCameraActive)
            {
                CloseInventory();
                Cursor.visible = false;
            }
        }

        if (Input.GetKeyDown(KeyCode.M))
        {
            if(!GameIsPaused && !InventoryOpen && !RaycastScript.Instance.gameFinished && player.tutorialSeen){
                mapCam.Priority = mapCam.Priority == 0 ? 2 : 0;
                if(player.mapCameraActive)
                {
                    StartCoroutine(Timer());
                }
                else
                {
                    player.mapCameraActive = true;
                    hud.enabled = false;
                }
            }
        }

    }


    IEnumerator Timer()
    {
        yield return new WaitForSeconds(2);
        hud.enabled = true;
        player.mapCameraActive = false;
    }

    //Pause Menu funtions
    public void Resume()
    {
        hud.enabled = true;
        pauseMenuUI.SetActive(false);
        GameIsPaused = false;

        if(Player.Instance.tutorialSeen)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Time.timeScale = 1f;
        }
    }

    void Pause()
    {
        Cursor.lockState = CursorLockMode.Confined;
        hud.enabled = false;
        pauseMenuUI.SetActive(true);
        Time.timeScale = 0f;
        GameIsPaused = true;
        footstepSound.enabled=false;
    }

    void Back()
    {
        settingsMenu.SaveSettings();
        settingsMenuUI.SetActive(false);
        pauseMenuMain.SetActive(true);
    }

    public void LoadMenu()
    {
        player.SavePlayer();
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex -1);
        Time.timeScale = 1f;
        GameIsPaused = false;
    }

    public void QuitGame()
    {
        player.SavePlayer();
        Debug.Log("Exit");
        Application.Quit();
    }


    //Inventory functions
    public void OpenInventory()
    {
        inventoryUI.SetActive(true);
        Cursor.lockState = CursorLockMode.Confined;
        InventoryOpen=true;
        Time.timeScale = 0f;
        inventory.ListItems();
    }

    public void CloseInventory()
    {
        inventoryUI.SetActive(false);
        InventoryOpen=false;
        Cursor.lockState = CursorLockMode.Locked;
        Time.timeScale = 1f;
    }

    public bool GameStopped()
    {
        bool stopped;
        if(GameIsPaused||InventoryOpen)
        {
            stopped=true;
        }
        else
        {
            stopped=false;
        }
        return stopped;
    }


}
