using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    public Animator animator;
    public AudioMixer audioMixer;
    public bool isActuallyMainMenu = false;

    private void Awake()
    {
        animator = GetComponent<Animator>();
    }

    private void Start()
    {
        if (isActuallyMainMenu)
        {
            animator.Play("FadeIn");

            if (audioMixer != null)
            {
                audioMixer.SetFloat("Volume", PlayerPrefs.GetFloat("Volume"));
            }
        }
    }
    public void QuitGame()
    {
        Application.Quit();
    }

    public void StartGame()
    {
        SceneManager.LoadScene(1);
    }

    public void FadeOut()
    {
        if (animator != null) 
            animator.Play("FadeOut");
    }


    public void RestartLevel()
    {
        string sceneName = SceneManager.GetActiveScene().name;
        Time.timeScale = 1f;
        SceneManager.LoadScene(sceneName);
    }


    public void LoadToMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }
}
