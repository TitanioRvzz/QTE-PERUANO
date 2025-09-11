using UnityEngine.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

public class MenuManager : MonoBehaviour
{
    [Header("Panels")]
    public GameObject pausePanel;
    public GameObject settingsPanel;

    [Header("Sliders")]
    public Slider sfxSlider;
    public Slider bgmSlider;
    public Slider masterSlider;

    private string previousScene = "MainMenu";
    private bool isPaused = false;

    void Start()
    {
        
        if (pausePanel != null)
            pausePanel.SetActive(false);
        if (settingsPanel != null)
            settingsPanel.SetActive(false);

       
        sfxSlider.value = PlayerPrefs.GetFloat("SFXVolume", 1f);
        bgmSlider.value = PlayerPrefs.GetFloat("BGMVolume", 1f);
        masterSlider.value = PlayerPrefs.GetFloat("MasterVolume", 1f);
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
        previousScene = "MainMenu";
        SceneManager.LoadScene("Settings");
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
        SceneManager.LoadScene("MainMenu");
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
       
    }

    public void SetBGMVolume(float value)
    {
        PlayerPrefs.SetFloat("BGMVolume", value);
        
    }

    public void SetMasterVolume(float value)
    {
        PlayerPrefs.SetFloat("MasterVolume", value);
        
    }

    public void ToggleFullScreen()
    {
        Screen.fullScreen = !Screen.fullScreen;
    }
}




