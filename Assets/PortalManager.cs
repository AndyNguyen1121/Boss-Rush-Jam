using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PortalManager : MonoBehaviour
{
    public LoadSceneOnTrigger sceneLoader;
    public AudioClip clip;
    public BossThemeManager bossThemeManager;

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            SoundManager.instance.PlaySoundFXClip(clip, transform.position, 0.5f, false);
            sceneLoader.FadeOut();
            bossThemeManager.FadeOut();
            PlayerManager.instance.playerMovementManager.canMove = false;
        }
    }
}
