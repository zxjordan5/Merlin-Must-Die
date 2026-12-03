using NUnit.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;
using UnityEngine.UI;
using UnityEngine.TextCore.Text;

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

    // The sprites for mechanics to associate with their controls
    [SerializeField] private List<Sprite> controlSprites;

    [SerializeField] private TMP_FontAsset font;
    [SerializeField] private int fontSize = 60;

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
            GameManager.Paused = true;
            GameManager.Player.ShowCrosshair(false);
            Time.timeScale = 0;
            this.gameObject.transform.localScale = new Vector3(1, 1, 1);
            playerActions.Disable();
        }
        else
        {
            // Unpauses and deactivates the pause screen
            GameManager.Paused = false;
            GameManager.Player.ShowCrosshair(true);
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
        int numControls = 6;

        // Loop through every quick control reference
        for (int i = 0; i < numControls; i++)
        {
            GameObject controlInstruction = new GameObject("Controls_" + i);
            Sprite controlSprite = null;

            // Text formatting
            TextMeshProUGUI textContents = controlInstruction.AddComponent<TextMeshProUGUI>();
            textContents.font = font;
            textContents.fontSize = fontSize;
            textContents.textWrappingMode = TextWrappingModes.NoWrap;

            // Get control instruction according to index
            switch (i)
            {
                // Move
                case 0:
                    if (playerDevice == InputManager.ControlScheme.Keyboard)
                        textContents.text = "Move | Left Mouse Button";
                    else textContents.text = "Move | Left Stick";
                    break;
                // Up input | i - 1 to account for 'case 0'
                case 1:
                    controlSprite = controlSprites[i - 1];
                    if (playerDevice == InputManager.ControlScheme.Keyboard)
                        textContents.text = "W";
                    else textContents.text = "Y";
                    break;
                // Left input
                case 2:
                    controlSprite = controlSprites[i - 1];
                    if (playerDevice == InputManager.ControlScheme.Keyboard)
                        textContents.text = "A";
                    else textContents.text = "X";
                    break;
                // Down input
                case 3:
                    controlSprite = controlSprites[i - 1];
                    if (playerDevice == InputManager.ControlScheme.Keyboard)
                        textContents.text = "S";
                    else textContents.text = "A";
                    break;
                // Right input
                case 4:
                    controlSprite = controlSprites[i - 1];
                    if (playerDevice == InputManager.ControlScheme.Keyboard)
                        textContents.text = "D";
                    else textContents.text = "B";
                    break;
                // Cast spell
                case 5:
                    if (playerDevice == InputManager.ControlScheme.Keyboard)
                        textContents.text = "Cast Spell | Space or Right Mouse Button";
                    else textContents.text = "Cast Spell | Right Trigger";
                    break;
            }

            // Where the sprite and text will live in the hierarchy
            GameObject spritesArea = this.transform.GetChild(1).transform.GetChild(0).gameObject;
            spritesArea.transform.localScale = new Vector3(1, 1, 1);

            // Now adding sprite, if it applies
            GameObject spriteObject = new GameObject("Sprite_" + i);
            if (controlSprite != null)
            {
                spriteObject.AddComponent<Image>();
                spriteObject.GetComponent<Image>().sprite = controlSprite;
            }
            
            // Setting objects into hierarchial order
            controlInstruction.transform.SetParent(spriteObject.transform);
            spriteObject.transform.SetParent(spritesArea.transform);
            spriteObject.transform.localScale = new Vector3(1, 1, 1);
            LayoutElement layout = spriteObject.AddComponent<LayoutElement>();
            layout.preferredHeight = 50;
            layout.preferredWidth = 50;
        }

        // Adding sprites to the contents

        // GO named "Contents" -> "Sprites"
        //GameObject spritesArea = this.transform.GetChild(1).transform.GetChild(0).gameObject;
        //Debug.Log(this.transform.GetChild(1).name);
        //Debug.Log(this.transform.GetChild(1).transform.GetChild(0).name);
        //for (int i = 0; i < controlSprites.Count; i++)
        //{
        //    GameObject spriteObject = new GameObject();
        //    spriteObject.AddComponent<Image>();
        //    spriteObject.GetComponent<Image>().sprite = controlSprites[i];
        //    spriteObject.transform.SetParent(spritesArea.transform);
        //    spriteObject.transform.localScale = new Vector3(1, 1, 1);
        //}
    }
}
