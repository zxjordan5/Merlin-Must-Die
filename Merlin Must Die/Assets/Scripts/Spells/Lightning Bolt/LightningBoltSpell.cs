using UnityEngine;

/// <summary>
/// Holds data for the Lightning Bolt spell. Inherits from Spell.cs
/// </summary>
public class LightningBoltSpell : Spell
{
    private AudioSource lightningSound;

    public override void Cast(Player player)
    {
        base.Cast(player);

        if (lightningSound == null)
        {
            AudioSource temp = Resources.Load<AudioSource>(AudioManager.lightningBoltCast);
            lightningSound = Instantiate(temp, transform.position, Quaternion.identity);
        }
        lightningSound.Play();

        Quaternion objRot = Quaternion.Euler(0, 0, player.AimAngle);
        Instantiate(spellObj, player.transform.position, objRot);
    }
}
