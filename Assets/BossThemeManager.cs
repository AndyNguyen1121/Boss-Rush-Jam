using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossThemeManager : MonoBehaviour
{
    public AudioSource src;
    public float initialVolume;

    private void Start()
    {
        initialVolume = src.volume;
        FadeIn();
    }

    public void FadeIn()
    {
        StartCoroutine(IncreaseVol(2));
    }

    public void FadeOut()
    {
        StartCoroutine(DecreaseVol(1));
    }

    public IEnumerator IncreaseVol(float time)
    {
        float startingVolume = src.volume;
        float elapsedTime = 0f;

        while (elapsedTime < time)
        {
            elapsedTime += Time.deltaTime;

            src.volume = Mathf.Lerp(0f, 1, elapsedTime/time);

            yield return null;
        }

        src.volume = startingVolume;
    }

    public IEnumerator DecreaseVol(float time)
    {
        float startingVolume = src.volume;
        float elapsedTime = 0f;

        while (elapsedTime < time)
        {
            elapsedTime += Time.deltaTime;

            src.volume = Mathf.Lerp(startingVolume, 0, elapsedTime / time);

            yield return null;
        }

        src.volume = 0f;
    }

}
