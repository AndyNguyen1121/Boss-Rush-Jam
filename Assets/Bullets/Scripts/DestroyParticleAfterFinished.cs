using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DestroyParticleAfterFinished : MonoBehaviour
{
    public ParticleSystem particle;

    private void OnParticleSystemStopped()
    {
        particle.gameObject.SetActive(false);
    }
}
