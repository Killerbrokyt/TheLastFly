using UnityEngine;
using System.Collections;
using System;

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
    PlayerMovement playerMovement;

    [Header("Invulnerability Effect")]
    [SerializeField] private Renderer [] shipRenderers;
    [SerializeField] private Color invulnerableColor = new Color(0.5f, 0.1f, 0.1f);
    [SerializeField] private int flashCount = 4;

    private Color [] originalColors;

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
        audioSource.Stop();
        audioSource.PlayOneShot(explosionAudio);
        if(current_health <= 0)
        {
            playerMovement.StopControlling();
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
}
