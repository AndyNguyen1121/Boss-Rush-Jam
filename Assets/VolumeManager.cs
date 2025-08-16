using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class VolumeManager : MonoBehaviour
{
    public AudioMixerGroup mixerGroup;
    public Slider slider;

    public void Start()
    {

        if (!PlayerPrefs.HasKey("Volume"))
        {
            PlayerPrefs.SetFloat("Volume", 0f);
            PlayerPrefs.Save();
        }

        slider.value = PlayerPrefs.GetFloat("Volume");

        mixerGroup.audioMixer.SetFloat("Volume", PlayerPrefs.GetFloat("Volume"));


        slider.onValueChanged.AddListener(delegate { ValueChangeCheck(); });
    }

    // Invoked when the value of the slider changes.
    public void ValueChangeCheck()
    {
        Debug.Log("Volume change");
        PlayerPrefs.SetFloat("Volume", slider.value);
        mixerGroup.audioMixer.SetFloat("Volume", PlayerPrefs.GetFloat("Volume"));
        PlayerPrefs.Save();

    }
}
