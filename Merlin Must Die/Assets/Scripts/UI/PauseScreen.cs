using TMPro;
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

    private InputManager.ControlScheme playerDevice;

    [SerializeField] private TextMeshProUGUI text;

    void Start()
    {
        // Hides pause screen sprite
        this.gameObject.transform.localScale = new Vector3();
        isPaused = false;
        activatePauseAction = InputManager.Instance.currentActionMap.FindAction("Pause");
        playerActions = InputManager.Instance.currentActionMap;
        playerDevice = InputManager.CurrentDevice;
        GetPauseScreenContents();
    }

    /// <summary>
    /// Checks to see if the pause game button was pressed
    /// </summary>
    void Update()
    {
        if (activatePauseAction.WasReleasedThisFrame())
        {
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

    /// <summary>
    /// Gets contents of pause screen based on the current control scheme
    /// </summary>
    private void GetPauseScreenContents()
    {
        string contents = "";
        if (playerDevice == InputManager.ControlScheme.Keyboard)
        {
            contents += "Left Mouse Button (LMB)\n";
            contents += "W\n";
            contents += "A\n";
            contents += "S\n";
            contents += "D\n";
            contents += "Spacebar / Right Mouse Button (RMB)\n";
        }
        else if (playerDevice == InputManager.ControlScheme.Controller)
        {
            contents += "Left Stick\n";
            contents += "Y\n";
            contents += "X\n";
            contents += "A\n";
            contents += "B\n";
            contents += "Right Trigger\n";
        }

        text.text = contents;
    }
}
