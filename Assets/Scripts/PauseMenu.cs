using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

/// <summary>
/// Menú de pausa de los niveles. Escape abre y cierra el menú, y un botón
/// abre el panel de volumen (VolumeSettings).
/// Este script va en un objeto SIEMPRE ACTIVO (el Canvas). Lo que se muestra y
/// oculta es "pausePanel", que debe ser un hijo suyo.
/// </summary>
public class PauseMenu : MonoBehaviour
{
    [Header("Panels")]
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private VolumeSettings volumeSettings;

    [Header("Input")]
    [SerializeField] private InputAction pauseAction = new InputAction("Pause", InputActionType.Button, "<Keyboard>/escape");

    [Header("Scenes")]
    [Tooltip("Nombre exacto de la escena del menú principal (tiene que estar en Build Settings)")]
    [SerializeField] private string mainMenuSceneName = "MainMenu";

    private void OnEnable()
    {
        pauseAction.performed += OnPausePressed;
        pauseAction.Enable();
    }

    private void OnDisable()
    {
        pauseAction.performed -= OnPausePressed;
        pauseAction.Disable();
    }

    private void Start()
    {
        pausePanel.SetActive(false);
    }

    private void OnDestroy()
    {
        Time.timeScale = 1f;
    }

    private void OnPausePressed(InputAction.CallbackContext context)
    {
        if (volumeSettings.IsOpen) CloseOptions();
        else if (pausePanel.activeSelf) Resume();
        else Pause();                            
    }

    public void Pause()
    {
        pausePanel.SetActive(true);
        Time.timeScale = 0f;
    }

    public void Resume()
    {
        pausePanel.SetActive(false);
        Time.timeScale = 1f;
    }

    public void OpenOptions()
    {
        pausePanel.SetActive(false);
        volumeSettings.OpenPanel();
    }

    public void CloseOptions()
    {
        volumeSettings.ClosePanel();
        pausePanel.SetActive(true);
    }

    public void GoToMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(mainMenuSceneName);
    }

    public void Retry()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
