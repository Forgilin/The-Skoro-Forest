using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Audio;
using Slider = UnityEngine.UI.Slider;
using Toggle = UnityEngine.UI.Toggle;

public class SettingsMenu : MonoBehaviour
{
    //Volume
    public AudioMixer audioMixer;

    //Resolution
    public TMP_Dropdown resolutionDropdown;
    Resolution[] resolutions;


    //variables for saving settings
    //Volume sliders
    public Slider mainVolumeSlider;
    public Slider musicVolumeSlider;
    public Slider SoundVolumeSlider;

    //Volume variables
    public float audioVolume;
    public float musicVolume;
    public float soundVolume;

    //Sensitivity slider
    public Slider sensitivitySlider;

    //Sensitivity variable
    public float sensitivity;

    //fullscreen
    public bool fullscreen;
    public Toggle fullscreenToggle;

    //resolution
    public int resolutionSave;

    //quality
    public int quality;
    public TMP_Dropdown qualityDropdown;

    public static SettingsMenu Instance;

    private void Awake()
    {
        
    }

    private void Start()
    {
        Instance = this;
        QualitySettings.SetQualityLevel(2);

        GetResolution();
        
        resolutionDropdown.value = resolutionSave;
        resolutionDropdown.RefreshShownValue();

        LoadSettings();
        LoadSettingsGUI();
    }

    public void GetResolution()
    {
        resolutions = Screen.resolutions;

        resolutionDropdown.ClearOptions();

        List<string> options = new List<string>();

        int currentResolutionIndex = 0;

        for (int i = 0; i < resolutions.Length; i++)
        {
            string option = resolutions[i].width + " x " + resolutions[i].height;
            options.Add(option);

            if (resolutions[i].width == Screen.currentResolution.width && resolutions[i].height == Screen.currentResolution.height)
            {
                currentResolutionIndex = i;
                
            }

        }

        resolutionDropdown.AddOptions(options);
        resolutionSave = currentResolutionIndex;
        
    }

    public void SetVolume(float volume)
    {
        audioMixer.SetFloat("volume", volume);
        audioVolume = volume;
    }

    public void SetMusicVolume(float volume)
    {
        audioMixer.SetFloat("musicVolume", volume);
        musicVolume = volume;
    }

    public void SetSoundVolume(float volume)
    {
        audioMixer.SetFloat("soundVolume", volume);
        soundVolume = volume;
    }

    public void SetSensitivity(float value)
    {
        MouseLook.Instance.mouseSensitivity = value;
        sensitivity = value;
    }

    public void SetSensitivityMenu(float value)
    {
        sensitivity = value;
    }


    public void SetQuality(int qualityIndex)
    {
        QualitySettings.SetQualityLevel(qualityIndex);
        quality = qualityIndex;
    }


    public void SetFullScreen(bool isFullScreen)
    {
        Screen.fullScreen = isFullScreen;
        fullscreen = isFullScreen;
    }

    public void SetResolution(int resolutionIndex)
    {
        Resolution resolution = resolutions[resolutionIndex];
        Screen.SetResolution(resolution.width, resolution.height, Screen.fullScreen);
        resolutionSave = resolutionIndex;
    }




    //Functions for loading and saving settings

    public void SaveSettings()
    {
        SaveSystem.SaveSettings(this);
        Debug.Log("Settings Saved");
    }

    bool saveExists;

    public void LoadSettings()
    {
        PlayerData data = SaveSystem.LoadSettings();

        if (data != null)
        {
            //loads volume
            audioVolume = data.volume;
            audioMixer.SetFloat("volume", audioVolume);

            musicVolume = data.musicVolume;
            audioMixer.SetFloat("musicVolume", musicVolume);

            soundVolume = data.soundVolume;
            audioMixer.SetFloat("soundVolume", soundVolume);

            //loads sensitivity
            sensitivity = data.sensitivity;

            //loads fullscreen settings
            fullscreen = data.fullscreen;
            SetFullScreen(fullscreen);

            //loads resolution
            GetResolution();
            resolutionSave = data.resolution;
            Resolution resolution = resolutions[resolutionSave];
            Screen.SetResolution(resolution.width, resolution.height, Screen.fullScreen);

            //loads quality
            quality = data.quality;
            QualitySettings.SetQualityLevel(quality);


            Debug.Log("Settings Loaded" + resolutionSave);

            saveExists = true;
        }
        else
        {
            saveExists = false;
        }

        
    }

    //Function for loading settings GUI
    public void LoadSettingsGUI()
    {
        if (saveExists)
        {
            PlayerData data = SaveSystem.LoadSettings();

            mainVolumeSlider.value = audioVolume;
            musicVolumeSlider.value = musicVolume;
            SoundVolumeSlider.value = soundVolume;

            sensitivitySlider.value = sensitivity;

            fullscreenToggle.isOn = fullscreen;

            resolutionDropdown.value = resolutionSave;
            resolutionDropdown.RefreshShownValue();

            qualityDropdown.value = quality;
        }
        
    }

}
