using TMPro;
using UnityEngine;

public class LevelNameText : MonoBehaviour
{
    /// <summary>
    /// Name of the level. Set on a per-scene basis in the unity editor
    /// </summary>
    [SerializeField] private string levelName;
    [SerializeField] private float fadeInTime = 1.0f;
    [SerializeField] private float waitTime = 3.0f;
    [SerializeField] private float fadeOutTime = 1.0f;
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
        StartCoroutine(Globals.FadeInAndFadeOutText(fadeInTime, waitTime, fadeOutTime, _text));
    }
}
