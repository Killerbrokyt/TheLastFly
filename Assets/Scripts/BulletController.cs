using UnityEngine;

public class BulletController : MonoBehaviour
{
    [Header("Bullet Settings")]
    [SerializeField] private float bulletLifeTime = 1f;
    [SerializeField] private ParticleSystem bulletParticleSystem;

    private int damage;
    private bool hasImpacted;

    public void SetDamage(int bulletDamage)
    {
        damage = bulletDamage;
    }

    private void OnEnable()
    {
        hasImpacted = false;

        // Las partículas van activas desde que se lanza la bala hasta que impacta o se desactiva
        bulletParticleSystem.Clear(true);
        bulletParticleSystem.Play(true);

        Invoke(nameof(DeactivateBullet), bulletLifeTime);
    }

    private void OnDisable()
    {
        CancelInvoke();
    }

    private void DeactivateBullet()
    {
        gameObject.SetActive(false);
    }

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("Bala impacta con: " + other.name, other);
        if (other.GetComponentInParent<PlayerMovement>() != null) return;

        if (other.CompareTag("Recharge") || other.CompareTag("Heal") || other.CompareTag("MapLimits")) return;

        if (hasImpacted) return;
        hasImpacted = true;

        if (other.CompareTag("Explosion") && other.TryGetComponent(out EnemyHeathManager enemy))
        {
            enemy.Impacted(damage);
        }

        if (other.CompareTag("Bomb") && other.TryGetComponent(out BombController bomb))
        {
            bomb.Explode();
        }

        DeactivateBullet();
    }
}