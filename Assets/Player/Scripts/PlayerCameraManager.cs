using Cinemachine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Rendering.DebugUI;

public class PlayerCameraManager : MonoBehaviour
{

    public CinemachineVirtualCamera virtualCamera;
    public CinemachineCameraOffset offset;

    public float maxPanDistance = 4f;

    public Vector3 originalPosition;

    private void Start()
    {
        originalPosition = offset.m_Offset;

    }
    void Update()
    {
        Vector3 mousePos = Input.mousePosition;

        Vector3 screenCenter = new Vector3(Screen.width / 2f, Screen.height / 2f, 0f);

        Vector3 dir = mousePos - screenCenter;

        float distanceFromCenter = dir.magnitude;

        dir.Normalize();

        float panFactor = Mathf.Clamp01(distanceFromCenter / (Screen.width / 2f)); 
        Vector3 targetPosition = originalPosition + dir * panFactor * maxPanDistance;

        offset.m_Offset = Vector3.Lerp(offset.m_Offset, targetPosition, 2f * Time.deltaTime);

    }
}
