using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;


[System.Serializable]

public class PlayerData
{
    //Player variables
    public int health;
    public int stamina;
    public int money;
    public float[] position;
    public float[] spawnPosition;

    public bool parkourTrophyPicked;
    public bool doorTrophyPicked;
    public bool labyrinthTrophyPicked;
    public bool tutorialFinished;
    


    public PlayerData (Player player)
    {
        health = player.currentHealth;
        stamina = player.currentStamina;
        money = player.money;

        position = new float[3];
        position[0] = player.playerBody.transform.position.x;
        position[1] = player.playerBody.transform.position.y;
        position[2] = player.playerBody.transform.position.z;
        
        spawnPosition = new float[3];
        spawnPosition[0] = player.spawnPosition.x;
        spawnPosition[1] = player.spawnPosition.y;
        spawnPosition[2] = player.spawnPosition.z;

        parkourTrophyPicked = player.ParkourTrophyPicked;
        doorTrophyPicked = player.DoorTrophyPicked;
        labyrinthTrophyPicked = player.LabyrinthTrophyPicked;

        tutorialFinished = player.tutorialSeen;

    }


    //Settings variables
    public float volume;
    public float musicVolume;
    public float soundVolume;
    public float sensitivity;
    public bool fullscreen;
    public int resolution;
    public int quality;


    public PlayerData (SettingsMenu settings)
    {
        volume = settings.audioVolume;
        musicVolume = settings.musicVolume;
        soundVolume = settings.soundVolume;
        fullscreen = settings.fullscreen;
        resolution = settings.resolutionSave;
        quality = settings.quality;
        sensitivity = settings.sensitivity;
    }

}
