using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;

public class SoundManager : MonoBehaviour
{
    public static SoundManager instance;
    public AudioMixerGroup audioMixer;

    public float initialVolume;

    [SerializeField] private AudioSource soundFXObject;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
    }

    public void PlaySoundFXClip(AudioClip audioClip, Vector3 spawnTransform, float volume, bool randomizePitch, float position = 0)
    {
        //spawn gameobject
        AudioSource audioSource = Instantiate(soundFXObject, spawnTransform, Quaternion.identity);
        //assign audioclip
        audioSource.clip = audioClip;
        //assigne volume
        audioSource.volume = volume;

        audioSource.outputAudioMixerGroup = audioMixer;

        if (randomizePitch) 
            audioSource.pitch = Random.Range(0.7f, 1f);
        //play sound

        audioSource.time = position;
        audioSource.Play();
        //get length of sound FX clip
        float clipLength = audioSource.clip.length;
        //destroy clip after it plays
        Destroy(audioSource.gameObject, clipLength);
    }

}
