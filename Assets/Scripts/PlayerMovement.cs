using System;
using UnityEngine;
using UnityEngine.InputSystem;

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

    Rigidbody rb;
    AudioSource audioSource;
    PlayerShooting playerShooting;
    bool isControlling = true;
    bool thrustRequested = false;
    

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
    }

    private void Update()
    {
        if (!isControlling) return;
        if (thrust.WasPressedThisFrame()) thrustRequested = true;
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
        // if(blink.IsPressed()) 
            
    }

    private void ProcessShooting()
    {
        if (shoot.IsPressed()) playerShooting.Shoot();
    }

    private void ProcessMove()
    {
        float input = move.ReadValue<float>();
        if (input == 0) return;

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
}