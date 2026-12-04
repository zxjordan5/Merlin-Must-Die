using System;
using UnityEngine;

/// <summary>
/// Fireball spell for testing
/// </summary>
[Serializable]
public class FireballSpell : Spell
{
    private AudioSource fireballSound;

    public override void Awake()
    {
        base.Awake();

        AudioSource temp = Resources.Load<AudioSource>(AudioManager.witchboltCast);
        fireballSound = Instantiate(temp, transform.position, Quaternion.identity);
    }

    /// <summary>
    /// Create fireball and launch it using the projectile component
    /// </summary>
    /// <param name="player"></param>
    public override void Cast(Player player)
    {
        base.Cast(player);

        if (fireballSound != null)
        {
            fireballSound.Play();
        }

        GameObject fbObj = Instantiate(spellObj, player.transform.position, player.transform.rotation);
        Projectile fbProjectile = fbObj.GetComponent<Projectile>();
        fbProjectile.LaunchProjectile(player.AimDirNorm);
    }
}
