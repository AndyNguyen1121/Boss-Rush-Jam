using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WeaponManager : MonoBehaviour
{
    [Header("MANUALLY ASSIGN BULLET IN INSPECTOR")]
    public GameObject bullet;
    public GameObject bounceBullet;
    public bool canBounce = false;

    [Header("Firing Attributes")]
    public LayerMask whatIsEnemy;
    public float fireRate;
    public Transform gunTip;
    private float elapsedTime;

    [Range(0f, 1f)]
    public float volume;

    private void Start()
    {
        elapsedTime = 0f;
    }

    private void Update()
    {
        elapsedTime += Time.deltaTime;
    }

    public void Shoot()
    {
        if (elapsedTime >= fireRate)
        {
            Ray mouseRay = PlayerManager.instance.mainCam.ScreenPointToRay(Input.mousePosition);
            GameObject newBullet = null;
            RaycastHit hit;
            Vector3 aimAssistDir = Vector3.zero;

            GameObject playerBullet = bullet;

            if (Physics.Raycast(mouseRay, out hit, Mathf.Infinity, whatIsEnemy))
            {
                aimAssistDir = hit.point - gunTip.transform.position;
            }

            if (canBounce)
            {
                playerBullet = bounceBullet;
            }

            if (aimAssistDir != Vector3.zero)
            {
                newBullet = Instantiate(playerBullet, gunTip.position, Quaternion.LookRotation(aimAssistDir));
            }
            else
            {
                newBullet = Instantiate(playerBullet, gunTip.position, Quaternion.LookRotation(gunTip.forward));
            }

            SoundManager.instance.PlaySoundFXClip(PlayerManager.instance.playerSoundManager.shootAudio, transform.position, volume, true);


            elapsedTime = 0f;
        }
    }
}
