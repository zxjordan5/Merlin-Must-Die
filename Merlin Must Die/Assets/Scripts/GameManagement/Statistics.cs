using UnityEngine;
using System.Collections.Generic;

public class Statistics : MonoBehaviour
{
    // ***** PLAYER STATISTICS ***** 
    // (general player statistics)
    #region Player Statistics
    private int _playerDeaths;
    private int _deathsPerLevel;
    private int _healthLost;
    private int _healthHealed;
    private float _distanceTraveled;
    #endregion

    //***** SPELL STATISTICS ***** 
    #region Spell Statistics
    private int _totalSpellsCast;
    private int _totalSpellsHit;
    private Dictionary<string, int> _spellsCast = new Dictionary<string, int>();
    private Dictionary<string, int> _spellsHit = new Dictionary<string, int>();
    private float _avgTimeBetweenSpells;

    /// <summary>
    /// Time between when a player puts in the first input of a spell and the last one
    /// </summary>
    private float _avgCastingTime;
    
    /// <summary>
    /// Once the first input of a spell is in, how likely is that spell to be cast vs canceled or misinputted 
    /// </summary>
    private float _spellSuccessRate;
    #endregion

    //***** EXCALIBUR STATISTICS *****
    #region Excalibur Statistics
    private int _totalAbilitiesCast;
    private Dictionary<string, int> _abilitiesCast = new Dictionary<string, int>();
    #endregion

    //***** ENEMY STATISTICS *****
    #region Enemy Statistics
    private int _totalEnemiesKilled;
    private Dictionary<string, int> _enemiesKilled = new Dictionary<string, int>();
    #endregion

    //***** PROGRESS / TIME STATISTICS *****
    #region Progress Statistics
    private float _playTime;
    private float _menuTime;
    private float _timePerLevel;
    #endregion

    //***** INPUT STATISTICS *****
    private Dictionary<InputManager.ControlScheme, float> _timePerDevice = new Dictionary<InputManager.ControlScheme, float>();
    private InputManager.ControlScheme _preferredControls;
}
