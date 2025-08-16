using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using TMPro;


public class BossCinematicCue : MonoBehaviour
{
    public Camera mainCamera;
    public Camera cinematicCamera;
    public AudioClip cinematicLine; // Audio clip for the boss line
    public float cinematicDuration = 5f; // Duration of the cinematic
    public TextMeshProUGUI cinematicText; // UI text for boss line
    public GameObject specialAttackPattern; // Reference to special attack prefab or method
    public AttackPatternManager attackPatternManager;

    private AudioSource audioSource;
    private BossShooting bossShooting; // Cached reference to BossShooting
    public BossMovement bossMovement; // Reference to the boss movement script or object
    private bool isMidFightCinematic = false;

    void Start()
    {
        // Ensure mainCamera is assigned (fall back to Camera.main)
        if (mainCamera == null)
        {
            mainCamera = Camera.main;
        }

        // Ensure cinematicCamera is assigned
        if (cinematicCamera == null)
        {
            Debug.LogError("Cinematic Camera is not assigned!");
        }

        // Cache the AudioSource and BossShooting component
        audioSource = GetComponent<AudioSource>();
        bossShooting = GetComponent<BossShooting>();
        bossMovement = GetComponent<BossMovement>();

        // Disable cinematic text at the start
        if (cinematicText != null)
        {
            cinematicText.gameObject.SetActive(false);
        }
    }

    public void TriggerMidFightCinematic()
    {
        if (isMidFightCinematic) return; // Prevent multiple triggers
        StartCoroutine(PlayMidFightCinematic());
    }

    private IEnumerator PlayMidFightCinematic()
    {
        isMidFightCinematic = true;

        // Disable the main camera and enable the cinematic camera
        mainCamera.gameObject.SetActive(false);
        cinematicCamera.gameObject.SetActive(true);

        // Enable the Audio Listener on the cinematic camera and disable on the main camera
        AudioListener mainCameraListener = mainCamera.GetComponent<AudioListener>();
        AudioListener cinematicCameraListener = cinematicCamera.GetComponent<AudioListener>();

        if (mainCameraListener != null) mainCameraListener.enabled = false;
        if (cinematicCameraListener != null) cinematicCameraListener.enabled = true;

        // Pause boss behavior and stop movement
        if (bossShooting != null)
        {
            bossShooting.enabled = false;
        }

        if (bossMovement != null)
        {
            bossMovement.isMovementStoppedCinematic = true; // Stop boss movement during cinematic
        }

        // Move cinematic camera to the correct position in front of the boss
        Vector3 directionToBoss = transform.position - cinematicCamera.transform.position;
        cinematicCamera.transform.rotation = Quaternion.LookRotation(directionToBoss);

        // Play cinematic line
        if (cinematicLine != null && audioSource != null)
        {
            audioSource.clip = cinematicLine;
            audioSource.Play();
        }

        // Show cinematic text
        if (cinematicText != null)
        {
            cinematicText.gameObject.SetActive(true);
            cinematicText.text = "You will not defeat me!";
        }

        yield return new WaitForSeconds(cinematicDuration - 2);

        /*if (attackPatternManager != null)
        {
            attackPatternManager.FireFanPattern(bossShooting.bulletSpawnPoint, bossShooting.target);
            yield return new WaitForSeconds(0.5f);
            attackPatternManager.FireFanPattern(bossShooting.bulletSpawnPoint, bossShooting.target);
            yield return new WaitForSeconds(0.5f);
            attackPatternManager.FireFanPattern(bossShooting.bulletSpawnPoint, bossShooting.target);
        }*/

        // Wait for the cinematic duration
        yield return new WaitForSeconds(1);

        // Hide cinematic text
        if (cinematicText != null)
        {
            cinematicText.gameObject.SetActive(false);
        }

        // Trigger special attack pattern
        if (specialAttackPattern != null)
        {
            Instantiate(specialAttackPattern, transform.position, Quaternion.identity);
        }

        // Switch back to the main camera
        cinematicCamera.gameObject.SetActive(false);
        mainCamera.gameObject.SetActive(true);

        // Disable the Audio Listener on the cinematic camera and enable on the main camera
        if (cinematicCameraListener != null) cinematicCameraListener.enabled = false;
        if (mainCameraListener != null) mainCameraListener.enabled = true;

        // Resume boss behavior and movement
        if (bossShooting != null)
        {
            bossShooting.enabled = true;
        }

        if (bossMovement != null)
        {
            bossMovement.isMovementStoppedCinematic = false; // Resume boss movement after cinematic
        }

        isMidFightCinematic = false;
    }

}
