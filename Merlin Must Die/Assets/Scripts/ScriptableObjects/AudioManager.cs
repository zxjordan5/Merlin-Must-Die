using UnityEngine;

[CreateAssetMenu(fileName = "AudioManager", menuName = "Scriptable Objects/AudioPaths")]
public class AudioManager : ScriptableObject
{
    #region Spell Audio
    [SerializeField]
    public const string dashCast = "Audio/Spells/Dash/Dash";
    public const string witchboltCast = "Audio/Spells/Witchbolt/Better_Fireball";
    public const string witchboltImpact = "Audio/Spells/Witchbolt/Fireball_Impact";
    public const string earthBarrierCast = "Audio/Spells/Earth_Barrier/Slower_Earth_Cast";
    public const string earthBarrierLand = "Audio/Spells/Earth_Barrier/Earth_Land";
    public const string earthBarrierSplash = "Audio/Spells/Earth_Barrier/Earth_Splash";
    public const string tidalWaveCast = "Audio/Spells/Tidal_Wave/Tidal_Wave";
    public const string tidalWaveImpact = "Audio/Spells/Tidal_Wave/Tidal_Wave_Impact";
    public const string lightningBoltCast = "Audio/Spells/Lightning_Bolt/LightningBoltCast";

    #endregion

    #region Player Audio

    public const string spellInput = "Audio/Player/Inputs/Spell_Input_1_Obj";
    public const string spellInput1 = "Audio/Player/Inputs/Spell_Input_2_Obj";
    public const string spellInput2 = "Audio/Player/Inputs/Spell_Input_3_Obj";
    public const string spellInput3 = "Audio/Player/Inputs/Spell_Input_4_Obj";
    public const string spellInput4 = "Audio/Player/Inputs/Spell_Input_5_Obj";
    public const string spellInput5 = "Audio/Player/Inputs/Spell_Input_6_Obj";
    public const string spellClear = "Audio/Player/Spell_Clear_Obj";
    //public const string spellCollapse

    #endregion

}
