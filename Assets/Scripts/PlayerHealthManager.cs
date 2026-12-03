using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

public class PlayerHealthManager : MonoBehaviour
{
    [SerializeField] private int max_Health = 100;
    private int current_health;
    [SerializeField] private int impactDamage = 25;
    [SerializeField] private int lifeHealed = 50;
    private float invulnerableTime = 3f;
    private bool isInvulnerable = false;
    AudioSource audioSource;
    [SerializeField] private AudioClip explosionAudio;
    [SerializeField] private float deathDelay = 3f;
    PlayerMovement playerMovement;

    [Header("Invulnerability Effect")]
    [SerializeField] private Renderer [] shipRenderers;
    [SerializeField] private Color invulnerableColor = new Color(0.5f, 0.1f, 0.1f);
    [SerializeField] private int flashCount = 4;
    
    [Header("Damage Sound")]
    [SerializeField] private AudioClip damageAudio;
    [SerializeField] private AudioSource sfxSource;

    private Color [] originalColors;
    public float HealthPercent => max_Health > 0 ? (float)current_health / max_Health : 0f;

    private void Start()
    {
        playerMovement = GetComponent<PlayerMovement>();
        audioSource = GetComponent<AudioSource>();
        current_health = max_Health;

        originalColors = new Color [shipRenderers.Length];
        for (int i = 0; i < shipRenderers.Length; i++)
        {
            originalColors [i] = shipRenderers [i].material.color;
        }
    }

    public void Impacted()
    {
        if (isInvulnerable) return;
        current_health -= impactDamage;
        Debug.Log("Vida: " + current_health.ToString());
        if (damageAudio != null) sfxSource.PlayOneShot(damageAudio);
        audioSource.Stop();
        audioSource.PlayOneShot(explosionAudio);
        if(current_health <= 0)
        {
            StartCoroutine(GetDeath());
            return;
        }
        StartCoroutine(Invulnerability());
    }

    private IEnumerator Invulnerability()
    {
        isInvulnerable = true;

        // Cada parpadeo = un tramo rojo + un tramo normal
        float step = invulnerableTime / (flashCount * 2);

        for (int i = 0; i < flashCount; i++)
        {
            SetFlash(true);
            yield return new WaitForSeconds(step);
            SetFlash(false);
            yield return new WaitForSeconds(step);
        }

        isInvulnerable = false;
    }

    private void SetFlash(bool on)
    {
        for (int i = 0; i < shipRenderers.Length; i++)
        {
            shipRenderers [i].material.color = on ? invulnerableColor : originalColors [i];
        }
    }

    public void HealPlayer()
    {
        current_health += lifeHealed;
        if(current_health > max_Health)
        {
            current_health = max_Health;
        } 
    }

    public bool HaveMaxHealth()
    {
        return current_health == max_Health;
    }

    private IEnumerator GetDeath()
    {
        playerMovement.StopControlling();
        yield return new WaitForSeconds(deathDelay);
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
