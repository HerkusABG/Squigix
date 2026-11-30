using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;

public class AudioClipDatabase : InitComponent
{
    [SerializeField]
    public Dictionary<string, AudioSource> Database
       = new Dictionary<string, AudioSource>
       {
           //{"csv", XlFileFormat.xlCSV},
           //{"html", XlFileFormat.xlHtml}
       };

    [SerializeField]
    AudioMixer mixer;

    public override void Initialize()
    {
        SFXPlayer.database = this;
    }

    public void ChangeSFXVolume(float input)
    {
        /*foreach(var entry in Database)
        {
            entry.Value.volume = input;
        }*/
        mixer.SetFloat("SFXVolume", Mathf.Lerp(-50, 15, input));
        mixer.GetFloat("SFXVolume", out float output);
       Debug.Log($" sfx value is now: {output}");


    }
}
