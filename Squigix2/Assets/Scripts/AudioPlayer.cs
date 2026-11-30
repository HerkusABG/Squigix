using System.Collections.Generic;
using UnityEngine;

public class AudioPlayer : InitComponent
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField]
    List<AudioSource> AudioList = new List<AudioSource>();

    [SerializeField]
    AudioClipDatabase audioClipDatabase;


    public override void Initialize()
    {
        foreach (AudioSource source in AudioList)
        {
            source.Play();
        }
    }

    public void ChangeVolume(int input, int maxValue, AudioType audioType)
    {
        float final = ((float)input / (float)maxValue);
        if (audioType == AudioType.Music)
        {
            AudioList[(int)audioType].volume = final;
            PlayerPrefs.SetFloat("MusicVolume", final);
        }
        else if(audioType == AudioType.Ambience)
        {
            AudioList[(int)audioType].volume = final;
            PlayerPrefs.SetFloat("AmbienceVolume", final);
        }
        else if (audioType == AudioType.SFX)
        {
            //insert SFX code here
            audioClipDatabase.ChangeSFXVolume(final);
            PlayerPrefs.SetFloat("SFXVolume", final);
        }
    }

    public void UISound()
    {
        SFXPlayer.PlaySFX("UI");
    }
}

public enum AudioType
{
    Music,
    Ambience,
    SFX
}
