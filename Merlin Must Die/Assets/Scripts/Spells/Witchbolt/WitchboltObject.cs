using UnityEngine;

public class WitchboltObject : SpellObject
{
    protected AudioSource hitSound;
    [SerializeField] protected ParticleSystem explosionParticles;
    [SerializeField] protected PushEnemy pushEnemy;
    

    protected override void EnemyCollision(Collider2D other)
    {
        base.EnemyCollision(other);

        pushEnemy.Push(other);
        Explode();
    }

    protected override void ObjectCollision(Collider2D other)
    {
        base.ObjectCollision(other);

        Explode();
    }

    /// <summary>
    /// Explosion - play hit sound, create particles, destroy.
    /// The particles and sound clip are responsible for deleting themselves
    /// </summary>
    protected void Explode()
    {
        if (hitSound == null)
        {
            AudioSource temp = Resources.Load<AudioSource>(AudioManager.witchboltImpact);
            hitSound = Instantiate(temp, transform.position, Quaternion.identity);
        }
        hitSound.Play();

        Instantiate(explosionParticles, transform.position, transform.rotation);
        Destroy(gameObject);
    }
}
