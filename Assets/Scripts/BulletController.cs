using UnityEngine;
using System.Collections;

public class BulletController : MonoBehaviour
{
    [Header("Bullet Settings")]
    [SerializeField] private float bulletLifeTime = 1f;
    [SerializeField] private ParticleSystem bulletParticleSystem;

    private BoxCollider boxCollider;
    private int damage;
    private bool hasImpacted;

    private void Awake()
    {
        boxCollider = GetComponent<BoxCollider>();
    }

    public void SetDamage(int bulletDamage)
    {
        damage = bulletDamage;
    }

    private void OnEnable()
    {
        // Estado limpio cada vez que sale del pool
        hasImpacted = false;
        boxCollider.enabled = true;
        bulletParticleSystem.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

        Invoke(nameof(DesactivateBullet), bulletLifeTime);
    }

    private void OnDisable()
    {
        CancelInvoke();
        StopAllCoroutines();
    }

    private void DesactivateBullet()
    {
        gameObject.SetActive(false);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Recharge") || other.CompareTag("Heal") || other.CompareTag("Player"))  return;

        if (hasImpacted) return;
        hasImpacted = true;

        CancelInvoke(nameof(DesactivateBullet));

        if (other.CompareTag("Explosion") && other.TryGetComponent(out EnemyHeathManager enemy))
        {
            enemy.Impacted(damage);
        }

        if (other.CompareTag("Bomb") && other.TryGetComponent(out BombController bomb))
        {
            bomb.Explode();
        }

        StartCoroutine(DeactivateAfterParticles());
    }

    private IEnumerator DeactivateAfterParticles()
    {
        boxCollider.enabled = false;
        bulletParticleSystem.Play();

        var main = bulletParticleSystem.main;
        yield return new WaitForSeconds(main.duration + main.startLifetime.constantMax);

        DesactivateBullet();
    }
}