using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }
    //public static bool Paused { get; private set; }
    public static Player Player { get; private set; }
    public static Grimoire Grimoire { get; private set; }
    public static Excalibur Excalibur { get; private set; }
    public static SceneTransitionController SceneTransitionController { get; private set; }
    
    // Pause and unpause the game
    public static bool Paused { get; set; }

    public static bool GameStarted { get; set; } = false;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);

            GameManager.Player = GetComponentInChildren<Player>();
            GameManager.Grimoire = GetComponentInChildren<Grimoire>();
            GameManager.Excalibur = GetComponentInChildren<Excalibur>();
            GameManager.Paused = false;
            GameManager.SceneTransitionController =  GetComponentInChildren<SceneTransitionController>();

            return;
        }
        //If there is already a game manager in the scene destroy it
        //(Probably for running levels individually)
        else
        {
            Destroy(gameObject);
        }
    }
}
