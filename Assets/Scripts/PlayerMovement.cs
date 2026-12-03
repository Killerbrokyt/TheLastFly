using DG.Tweening;
using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Windows;

public class PlayerMovement : MonoBehaviour
{
    [Header("Input Actions")]
    [SerializeField] private InputAction thrust;
    [SerializeField] private InputAction move;
    [SerializeField] private InputAction shoot;
    [SerializeField] private InputAction blink;

    [Header("Movement Settings")]
    [SerializeField] private float moveForce = 5f;
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private ParticleSystem thrustParticleSystem;

    [Header("Audio Settings")]
    [SerializeField] private AudioClip thrustAudioClip;

    [Header("Animation")]
    [SerializeField] private Animator flyAnimator;
    [SerializeField] private string flapStateName = "Aleteo";
    private int flapStateHash;

    [Header("Blink Settings")]
    [SerializeField] private float blinkDistance = 4f;
    [SerializeField] private float blinkCooldown = 1f;
    [SerializeField] private float blinkWallMargin = 0.1f;
    [SerializeField] private CanvasGroup blackScreen;
    [SerializeField] private float fadeInTime = 0.1f;
    [SerializeField] private float blackHoldTime = 0.05f;
    [SerializeField] private float fadeOutTime = 0.2f;

    bool blinkRequested = false;
    float lastBlinkTime = -Mathf.Infinity;
    float facingDirection = 1f;

    Rigidbody rb;
    AudioSource audioSource;
    PlayerShooting playerShooting;
    bool isControlling = true;
    bool thrustRequested = false;
    Quaternion rightRotation;
    Quaternion leftRotation;
    public float IdleTime { get; private set; }


    void OnEnable()
    {
        thrust.Enable();
        move.Enable();
        shoot.Enable();
        blink.Enable();
    }

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        audioSource = GetComponent<AudioSource>();
        playerShooting = GetComponent<PlayerShooting>();
        rb.freezeRotation = true;
        if (flyAnimator == null) flyAnimator = GetComponentInChildren<Animator>();
        flapStateHash = Animator.StringToHash(flapStateName);
        rightRotation = transform.rotation;
        leftRotation = Quaternion.Euler(0f, 180f, 0f) * rightRotation;
    }

    private void Update()
    {
        if (!isControlling) return;
        if (thrust.WasPressedThisFrame()) thrustRequested = true;
        if (blink.WasPressedThisFrame()) blinkRequested = true;
        bool hasInput = thrust.IsPressed() || shoot.IsPressed() || blink.IsPressed() || move.ReadValue<float>() != 0f;
        IdleTime = hasInput ? 0f : IdleTime + Time.deltaTime;
    }

    void FixedUpdate()
    {
        if (!isControlling) return;
        ProcessThrust();
        ProcessMove();
        ProcessShooting();
        ProcessBlink();
    }

    private void ProcessBlink()
    {
        if (!blinkRequested) return;
        blinkRequested = false;

        if (Time.time - lastBlinkTime < blinkCooldown) return;
        lastBlinkTime = Time.time;

        float direction = facingDirection;

        DOTween.Sequence()                                  // Hace la animación de fundido a negro
            .Append(blackScreen.DOFade(1f, fadeInTime))
            .AppendCallback(() => BlinkTeleport(direction))
            .AppendInterval(blackHoldTime)                                   
            .Append(blackScreen.DOFade(0f, fadeOutTime))                     
            .SetLink(gameObject);
    }

    private void ProcessShooting()
    {
        if (shoot.IsPressed()) playerShooting.Shoot();
    }

    private void ProcessMove()
    {
        float input = move.ReadValue<float>();
        if (input == 0) return;

        facingDirection = Mathf.Sign(input);
        transform.rotation = facingDirection > 0 ? rightRotation : leftRotation;

        Vector3 newPosition = rb.position + Vector3.right * (input * moveSpeed * Time.fixedDeltaTime);
        rb.MovePosition(newPosition);
    }

    private void ProcessThrust()
    {
        if (thrustRequested)
        {
            StartThrusting();
            thrustRequested = false;
        } else
        {
            StopThrusting();
        }
    }

    private void StartThrusting()
    {
        Vector3 v = rb.linearVelocity;
        rb.linearVelocity = v - Vector3.Project(v, transform.up);
        rb.AddRelativeForce(Vector3.up * moveForce, ForceMode.Impulse);
        thrustParticleSystem.Play();
        audioSource.PlayOneShot(thrustAudioClip);
        flyAnimator.Play(flapStateHash, 0, 0f);
    }

    private void StopThrusting()
    {
        thrustParticleSystem.Stop();
        audioSource.Stop();
    }

    public void StopControlling()
    {
        isControlling = false;
    }

    private void BlinkTeleport(float direction)
    {
        Vector3 dir = Vector3.right * direction;
        float distance = blinkDistance;

        float nearest = float.MaxValue;
        foreach (RaycastHit hit in rb.SweepTestAll(dir, blinkDistance, QueryTriggerInteraction.Collide))
        {
            Collider c = hit.collider;

            if (c.CompareTag("Explosion")) continue;                    // Se puede atravesar
            if (c.isTrigger && !c.CompareTag("LandingPad")) continue;   // triggers: solo bloquea LandingPad

            if (hit.distance < nearest) nearest = hit.distance;
        }

        if (nearest < float.MaxValue)
        {
            distance = Mathf.Max(0f, nearest - blinkWallMargin);
        }

        rb.position += dir * distance;
    }

    public void ExitHouse()
    {
        Vector3 newPosition = rb.position + Vector3.right * (50 * moveSpeed * Time.fixedDeltaTime);
        rb.MovePosition(newPosition);
    }
}