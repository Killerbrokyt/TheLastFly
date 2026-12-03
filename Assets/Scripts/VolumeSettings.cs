using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

/// <summary>
/// Panel de volumen (general, música y efectos) conectado a un AudioMixer.
/// - Guarda los valores en PlayerPrefs y los aplica al empezar cada escena.
/// - Se abre y se cierra con OpenPanel / ClosePanel (desde un botón del menú
///   principal o desde el menú de pausa, vía PauseMenu).
/// Este script va en un objeto SIEMPRE ACTIVO (el Canvas). Lo que se muestra y
/// oculta es el objeto "panel", que debe ser un hijo suyo.
/// </summary>
public class VolumeSettings : MonoBehaviour
{
    [Header("Audio")]
    [SerializeField] private AudioMixer mixer;

    [Header("Sliders")]
    [SerializeField] private Slider masterSlider;
    [SerializeField] private Slider musicSlider;
    [SerializeField] private Slider sfxSlider;

    [Header("Panel")]
    [Tooltip("Objeto que se muestra/oculta (fondo oscuro + sliders). No puede ser el mismo que lleva este script")]
    [SerializeField] private GameObject panel;

    // Nombres de los parámetros expuestos en el AudioMixer (también son las claves de PlayerPrefs)
    private const string MasterParam = "MasterVolume";
    private const string MusicParam = "MusicVolume";
    private const string SfxParam = "SFXVolume";

    private const float DefaultVolume = 0.75f;
    private const float MinVolume = 0.0001f; // log10(0) no existe, así que nunca bajamos de aquí

    public bool IsOpen => panel != null && panel.activeSelf;

    private void Start()
    {
        InitSlider(masterSlider, MasterParam);
        InitSlider(musicSlider, MusicParam);
        InitSlider(sfxSlider, SfxParam);

        if (panel != null) panel.SetActive(false);
    }

    private void InitSlider(Slider slider, string param)
    {
        if (slider == null) return;

        slider.minValue = MinVolume;
        slider.maxValue = 1f;

        // Carga el valor guardado, lo muestra en el slider y lo aplica al mixer
        float saved = PlayerPrefs.GetFloat(param, DefaultVolume);
        slider.SetValueWithoutNotify(saved);
        ApplyVolume(param, saved);

        slider.onValueChanged.AddListener(value => SetVolume(param, value));
    }

    private void SetVolume(string param, float value)
    {
        ApplyVolume(param, value);
        PlayerPrefs.SetFloat(param, value);
    }

    private void ApplyVolume(string param, float value)
    {
        // El slider es lineal (0-1) y el mixer trabaja en decibelios
        mixer.SetFloat(param, Mathf.Log10(Mathf.Clamp(value, MinVolume, 1f)) * 20f);
    }

    public void OpenPanel()
    {
        panel.SetActive(true);
    }

    public void ClosePanel()
    {
        panel.SetActive(false);
        PlayerPrefs.Save();
    }
}