using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PillarSliderManager : MonoBehaviour
{
    public Slider slider;

    public Camera mainCam;

    private void Start()
    {
        mainCam = Camera.main;
        slider = GetComponentInChildren<Slider>();
    }

    private void Update()
    {
        slider.transform.LookAt(slider.transform.position + mainCam.transform.rotation * Vector3.forward, mainCam.transform.rotation * Vector3.up);
    }
}
