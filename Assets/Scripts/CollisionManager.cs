using UnityEngine;
using System.Collections;
public class CollisionManager : MonoBehaviour
{
    [Header("Audio Settings")]
    [SerializeField] private AudioClip landingAudio;
    //[SerializeField] private AudioClip explosionAudio;

    [Header("Particles Settings")]
    [SerializeField] private ParticleSystem explosionParticleSystem;
    AudioSource audioSource;
    PlayerMovement playerMovement;
    PlayerHealthManager playerHealthManager;
    PlayerShooting playerShooting;
    [SerializeField] private GameController gameController;
    [SerializeField] private float nextLevelDelay = 3f;

    private void Start()
    {
        audioSource = GetComponent<AudioSource>();
        playerMovement = GetComponent<PlayerMovement>();
        playerHealthManager = GetComponent<PlayerHealthManager>();
        playerShooting = GetComponent<PlayerShooting>();
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision != null) 
        {
            switch (collision.gameObject.tag)
            {
                case "LaunchPad":
                    Debug.Log("Empezo");
                    break;
                case "Explosion":
                    playerHealthManager.Impacted();
                    // isControllable = false;
                    // audioSource.Stop();
                    // audioSource.PlayOneShot(explosionAudio);
                    // explosionParticleSystem.Play();
                    break;
                case "Bomb":
                    if (collision.gameObject.TryGetComponent(out BombController bomb) && bomb.Explode())
                    {
                        playerHealthManager.Impacted();
                    }
                    break;
                default:
                    break;
            }
        }
    }
    private void OnTriggerEnter(Collider other)
    {
        switch (other.gameObject.tag)
        {
            case "Recharge":
                if (!playerShooting.HaveMaxAmmo())
                {
                    playerShooting.RechargeBullets();
                    Destroy(other.gameObject);
                }
                break;

            case "Heal":
                if (!playerHealthManager.HaveMaxHealth())
                {
                    playerHealthManager.HealPlayer();
                    Destroy(other.gameObject);
                    // Podria hacer sonido
                }
                break;
            case "LandingPad":
                StartCoroutine(GoToNextLevel());
                break;
            default:
                break;
        }
    }
    private IEnumerator GoToNextLevel()
    {
        playerMovement.StopControlling();
        playerMovement.ExitHouse();
        audioSource.Stop();
        audioSource.PlayOneShot(landingAudio);
        yield return new WaitForSeconds(nextLevelDelay);
        gameController.NextLevel();
    }
}
