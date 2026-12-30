using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
    [Header("UI Elements")] [SerializeField]
    private GameObject mainMenu;

    [SerializeField] private GameObject settingsMenu;
    [SerializeField] private GameObject creditsMenu;

    [Header("Volume Settings")] [SerializeField]
    private Slider musicVolumeSlider;

    [SerializeField] private Slider soundVolumeSlider;
    [SerializeField] private AudioSource musicAudioSource;
    [SerializeField] private AudioSource soundAudioSource;

    [Header("Display Settings")] [SerializeField]
    private Toggle fullscreenToggle;

    [SerializeField] private Dropdown resolutionDropdown;
    [SerializeField] private Toggle windowedToggle;

    [Header("Misc Settings")] [SerializeField]
    private string mainMenuSceneName = "Menu";

    [SerializeField] private string gameSceneName = "Game";

    private void Start()
    {
        musicAudioSource = AudioManager.instance.GetSource("M_MainTheme");
        soundAudioSource = AudioManager.instance.GetSource("BuyUpgrade");

        InitializeSettings();
        AudioManager.instance.Play("M_MainTheme");
    }

    public void SaveSettings()
    {
        musicAudioSource.volume = musicVolumeSlider.value;
        soundAudioSource.volume = soundVolumeSlider.value;

        Screen.SetResolution(GetScreenWidthFromDropdown(), GetScreenHeightFromDropdown(), fullscreenToggle.isOn);

        PlayerPrefs.SetFloat("MusicVolume", musicVolumeSlider.value);
        PlayerPrefs.SetFloat("SoundVolume", soundVolumeSlider.value);
        PlayerPrefs.Save();

        Debug.Log("Settings Saved.");
    }

    public void SetFullscreen(bool value)
    {
        Screen.fullScreen = value;
        windowedToggle.SetIsOnWithoutNotify(!value);
    }

    public void SetWindowed(bool value)
    {
        Screen.fullScreen = !value;
        fullscreenToggle.SetIsOnWithoutNotify(!value);
    }

    private void InitializeSettings()
    {
        musicVolumeSlider.value = PlayerPrefs.GetFloat("MusicVolume", 0.5f);
        soundVolumeSlider.value = PlayerPrefs.GetFloat("SoundVolume", 1f);

        fullscreenToggle.isOn = Screen.fullScreen;

        InitializeResolutionDropdown();

        windowedToggle.isOn = !Screen.fullScreen;
    }

    private void InitializeResolutionDropdown()
    {
        resolutionDropdown.ClearOptions();

        Resolution[] resolutions = Screen.resolutions;
        var options = new System.Collections.Generic.List<string>();

        foreach (var resolution in resolutions)
        {
            var label = resolution.width + " x " + resolution.height;

            if (!options.Contains(label))
                options.Add(label);
        }

        resolutionDropdown.AddOptions(options);
        resolutionDropdown.value = Mathf.Max(0, options.IndexOf(Screen.width + " x " + Screen.height));
    }

    public void StartGame() => SceneManager.LoadScene(gameSceneName);

    public void OpenSettings()
    {
        mainMenu.SetActive(false);
        settingsMenu.SetActive(true);
    }

    public void OpenCredits()
    {
        mainMenu.SetActive(false);
        creditsMenu.SetActive(true);
    }

    public void QuitGame() => Application.Quit();

    public void ReturnToMainMenu() => SceneManager.LoadScene(mainMenuSceneName);

    public void SetMusicVolume(float value) => musicAudioSource.volume = musicVolumeSlider.value;

    public void SetSoundVolume(float value) => soundAudioSource.volume = soundVolumeSlider.value;

    private int GetScreenWidthFromDropdown()
    {
        string selectedResolution = resolutionDropdown.options[resolutionDropdown.value].text;
        int width = int.Parse(selectedResolution.Split('x')[0].Trim());
        return width;
    }

    private int GetScreenHeightFromDropdown()
    {
        string selectedResolution = resolutionDropdown.options[resolutionDropdown.value].text;
        int height = int.Parse(selectedResolution.Split('x')[1].Trim());
        return height;
    }
}