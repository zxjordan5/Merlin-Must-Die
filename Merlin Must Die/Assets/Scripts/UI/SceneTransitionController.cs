using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;


public class SceneTransitionController : MonoBehaviour
{
    [SerializeField] private float transitionSpeed = 2.0f;
    private Image _image;

    private bool _shouldReveal = false;
    private bool _transitionInProgress;

    public bool ShouldReveal { get => _shouldReveal; set => _shouldReveal = value; }


    void Awake()
    {
        _image = GetComponent<Image>();
        _shouldReveal = true;
        _transitionInProgress = false;
    }

    // Whenever a scene is loaded, shouldReveal is set to true
    // these are needed since our scene transition controller is persistent across scenes
    private void OnEnable()
    {
        SceneManager.sceneLoaded += ResetShouldReveal;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= ResetShouldReveal;
    }

    private void ResetShouldReveal(Scene scene, LoadSceneMode mode)
    {
        _shouldReveal = true;
    }

    // Update is called once per frame
    void Update()
    { 
        if (_shouldReveal)
        {
            _image.material.SetFloat(
                "_Cutoff", 
                Mathf.MoveTowards(
                    _image.material.GetFloat("_Cutoff"), 
                    1.1f, 
                    transitionSpeed * Time.deltaTime
                    )
                );
        }
        else
        {
            _image.material.SetFloat(
                "_Cutoff",
                Mathf.MoveTowards(
                    _image.material.GetFloat("_Cutoff"),
                    -0.1f - _image.material.GetFloat("_Smoothing"),
                    transitionSpeed * Time.deltaTime
                    )
                );
        }
    }

    public IEnumerator TransitionScene(int levelNumber)
    {
        string scenePath;
        switch (levelNumber)
        {
            // 2nd level should lead to the win screen
            case 2:
                Debug.Log("loading win + " + levelNumber);
                scenePath = LevelScenePaths.WinScene;
                break;
            // 2nd level is the default
            default:
                Debug.Log("loading lv2 + " + levelNumber);
                scenePath = LevelScenePaths.LevelTwo;
                break;
        }

        yield return TransitionToScene(scenePath);
    }

    public IEnumerator TransitionToScene(string scenePath)
    {
        if (_transitionInProgress)
        {
            yield break;
        }

        _transitionInProgress = true;
        ShouldReveal = false;

        while (_image.material.GetFloat("_Cutoff") != -0.1f - _image.material.GetFloat("_Smoothing"))
        {
            yield return null;
        }

        _transitionInProgress = false;
        GlobalSceneManager.Instance.ChangeScene(scenePath);
    }
}
