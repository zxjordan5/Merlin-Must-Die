using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// When player presses the pause button, the pause screen is opened and stops game time
/// </summary>
public class PauseScreen : MonoBehaviour
{
    // Whether or not the game is paused. Pauses when the player presses the pause screen
    // (see documentation for the specific key)
    public bool isPaused;

    // The button for pausing the game
    private InputAction activatePauseAction;

    // Needs access to attack input scheme to pause it
    private InputActionMap playerActions;

    void Start()
    {
        this.gameObject.transform.localScale = new Vector3();
        isPaused = false;
        activatePauseAction = InputManager.Instance.currentActionMap.FindAction("Pause");
        playerActions = InputManager.Instance.currentActionMap;
    }

    void Update()
    {
        if (activatePauseAction.WasReleasedThisFrame())
        {
            Debug.Log("Paused");
            PauseGame();
        }
    }
    
    /// <summary>
    /// Pauses the game when player presses Esc (KB/M) or Start (Controller)
    /// </summary>
    private void PauseGame()
    {
        isPaused = !isPaused;
        if (isPaused)
        {
            // Pauses and activates the pause screen
            Time.timeScale = 0;
            this.gameObject.transform.localScale = new Vector3(1, 1, 1);
            playerActions.Disable();
        }
        else
        {
            // Unpauses and deactivates the pause screen
            Time.timeScale = 1;
            this.gameObject.transform.localScale = new Vector3();
            playerActions.Enable();
        }
        activatePauseAction.Enable();
    }
}
