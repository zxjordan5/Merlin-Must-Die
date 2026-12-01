using TMPro;
using UnityEngine;

public class LevelNameText : MonoBehaviour
{
    /// <summary>
    /// Name of the level. Set on a per-scene basis in the unity editor
    /// </summary>
    [SerializeField] private string levelName;
    private TextMeshProUGUI _text;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        _text = GetComponentInChildren<TextMeshProUGUI>();
        _text.SetText(levelName);
    }

    void Start()
    {
        // TODO: Play sound effect for loading in text
        StartCoroutine(Globals.FadeInAndFadeOutText(1.0f, 3.0f, 1.0f, _text));
    }
}
