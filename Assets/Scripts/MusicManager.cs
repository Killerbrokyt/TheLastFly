using UnityEngine;

/// <summary>
/// Música de fondo persistente entre escenas.
/// Se coloca (como prefab) en el menú y en cada escena:
/// - Si la escena usa la misma música que ya suena, sigue sin cortarse.
/// - Si usa otra, cambia a la nueva.
/// - Si no tiene música asignada, se mantiene la que ya estaba sonando.
/// </summary>
[RequireComponent(typeof(AudioSource))]
public class MusicManager : MonoBehaviour
{
    public static MusicManager Instance { get; private set; }

    [SerializeField] private AudioClip music;
    [SerializeField, Range(0f, 1f)] private float volume = 0.5f;

    private AudioSource source;

    private void Awake()
    {
        // Ya existe uno (viene de la escena anterior): le pasamos la música de esta escena y nos destruimos
        if (Instance != null)
        {
            Instance.Play(music);
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        source = GetComponent<AudioSource>();
        source.loop = true;
        source.playOnAwake = false;
        source.spatialBlend = 0f; // 2D: se oye igual en toda la escena
        source.volume = volume;
    }

    private void Start()
    {
        // Los duplicados no hacen nada, ya se han destruido
        if (Instance != this) return;

        Play(music);
    }

    public void Play(AudioClip clip)
    {
        if (clip == null) return;                           // sin música en esta escena: se mantiene la actual
        if (source.clip == clip && source.isPlaying) return; // la misma canción: no se reinicia

        source.clip = clip;
        source.Play();
    }

    public void Stop()
    {
        source.Stop();
    }

    public void SetVolume(float newVolume)
    {
        volume = Mathf.Clamp01(newVolume);
        source.volume = volume;
    }
}
