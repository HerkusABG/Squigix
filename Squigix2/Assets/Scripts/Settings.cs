using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Settings : InitComponent
{
    [SerializeField]
    AudioPlayer audioPlayer;

    [SerializeField]
    List<GameObject> SliderList = new List<GameObject>();

    [SerializeField]
    TMP_Dropdown ResolutionDropdown;

    Vector2[] resolutions = {new Vector2(1920,1080), new Vector2(1536, 864), new Vector2(1366, 768)};

    private bool isFullscreenActive;
    
    public override void Initialize()
    {
        isFullscreenActive = true;


        Slider sliderMusic = SliderList[0].GetComponent<Slider>();
        sliderMusic.value = PlayerPrefs.GetFloat("MusicVolume") * sliderMusic.maxValue;

        Slider sliderAmbient = SliderList[1].GetComponent<Slider>();
        sliderAmbient.value = PlayerPrefs.GetFloat("AmbienceVolume") * sliderAmbient.maxValue;

        Slider sliderSFX = SliderList[2].GetComponent<Slider>();
        sliderSFX.value = PlayerPrefs.GetFloat("SFXVolume") * sliderSFX.maxValue;


    }

    public void AudioChange(int audioType)
    {
        Slider slider = SliderList[audioType].GetComponent<Slider>();
        audioPlayer.ChangeVolume((int)slider.value, (int)slider.maxValue, (AudioType)audioType);
    }

    public void ToggleWindowedMode()
    {
        //Screen.fullScreen = !Screen.fullScreen;
        isFullscreenActive = !isFullscreenActive;
        Screen.fullScreen = isFullscreenActive;
    }

    public void DropdownActivated()
    {
        Vector2 newResolution = resolutions[ResolutionDropdown.value];
        Screen.SetResolution((int)newResolution.x, (int)newResolution.y, isFullscreenActive);
        //SetResolution(int width, int height, FullScreenMode fullscreenMode, RefreshRate preferredRefreshRate)
        Debug.Log($"Changing the resolution to {newResolution}");
    }
}
