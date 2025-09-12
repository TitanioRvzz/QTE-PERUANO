using UnityEngine.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Audio;

public class MenuManager : MonoBehaviour
{
    [Header("Panels")]
    public GameObject pausePanel;
    public GameObject settingsPanel;

    [Header("Sliders")]
    public Slider sfxSlider;
    public Slider bgmSlider;
    public Slider masterSlider;

    private string previousScene = "Menu";
    private bool isPaused = false;
    public AudioMixer audioMixer;

    void Start()
    {
        if (pausePanel != null)
            pausePanel.SetActive(false);
        if (settingsPanel != null)
            settingsPanel.SetActive(false);
        sfxSlider.value = PlayerPrefs.GetFloat("SFXVolume", 1f);
        bgmSlider.value = PlayerPrefs.GetFloat("BGMVolume", 1f);
        masterSlider.value = PlayerPrefs.GetFloat("MasterVolume", 1f);
        audioMixer.SetFloat("SFXVolume", Mathf.Lerp(-80f, 0f, sfxSlider.value));
        audioMixer.SetFloat("BGMVolume", Mathf.Lerp(-80f, 0f, bgmSlider.value));
        audioMixer.SetFloat("MasterVolume", Mathf.Lerp(-80f, 0f, masterSlider.value));
    }



    void Update()
    {
       
        if (SceneManager.GetActiveScene().name == "Game")
        {
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                if (isPaused)
                    ResumeGame();
                else
                    PauseGame();
            }
        }
    }

    // --- MENU PRINCIPAL ---

    public void StartGame()
    {
        SceneManager.LoadScene("Game");
    }

    public void OpenSettingsFromMenu()
    {
        previousScene = "Menu";
        SceneManager.LoadScene("Config");
    }

    public void QuitGame()
    {
        Debug.Log("Quit Game");
        Application.Quit();
    }

    // --- IN GAME ---

    public void PauseGame()
    {
        isPaused = true;
        if (pausePanel != null)
            pausePanel.SetActive(true);
        Time.timeScale = 0f; 
    }

    public void ResumeGame()
    {
        isPaused = false;
        if (pausePanel != null)
            pausePanel.SetActive(false);
        Time.timeScale = 1f; 
    }

    public void OpenSettingsFromPause()
    {
        previousScene = "Game";
        if (settingsPanel != null)
            settingsPanel.SetActive(true);
        if (pausePanel != null)
            pausePanel.SetActive(false);
    }

    public void CloseSettingsFromPause()
    {
        if (settingsPanel != null)
            settingsPanel.SetActive(false);
        if (pausePanel != null)
            pausePanel.SetActive(true);
    }

    public void ReturnToMainMenu()
    {
        Time.timeScale = 1f; 
        SceneManager.LoadScene("Menu");
    }

    // --- CONFIGURACIONES ---

    public void ReturnFromSettings()
    {
        if (previousScene == "Game")
        {
            if (settingsPanel != null)
                settingsPanel.SetActive(false);
            if (pausePanel != null)
                pausePanel.SetActive(true);
        }
        else
        {
            SceneManager.LoadScene(previousScene);
        }
    }

    public void SetSFXVolume(float value)
    {
        PlayerPrefs.SetFloat("SFXVolume", value);
        float dB = Mathf.Lerp(-80f, 0f, value);
        audioMixer.SetFloat("SFXVolume", dB);
    }
    public void SetBGMVolume(float value)
    {
        PlayerPrefs.SetFloat("BGMVolume", value);
        float dB = Mathf.Lerp(-80f, 0f, value);
        audioMixer.SetFloat("BGMVolume", dB);
    }
    public void SetMasterVolume(float value)
    {
        PlayerPrefs.SetFloat("MasterVolume", value);
        float dB = Mathf.Lerp(-80f, 0f, value);
        audioMixer.SetFloat("MasterVolume", dB);
    }

}




