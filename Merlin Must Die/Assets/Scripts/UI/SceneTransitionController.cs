using UnityEngine;
using UnityEngine.UI;


public class SceneTransitionController : MonoBehaviour
{
    [SerializeField] private float revealSpeed = 2.0f;
    [SerializeField] private float fadeOutSpeed = 1.0f;
    private Image _image;

    private bool _shouldReveal = false;
    private bool _transitionRequested;
    private int _levelNum;

    public bool ShouldReveal { get => _shouldReveal; set => _shouldReveal = value; }


    void Awake()
    {
        _image = GetComponent<Image>();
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
                    revealSpeed * Time.deltaTime
                    )
                );
        }
        else
        {
            float cutoffTarget = -0.1f - _image.material.GetFloat("_Smoothing");
            _image.material.SetFloat(
                "_Cutoff",
                Mathf.MoveTowards(
                    _image.material.GetFloat("_Cutoff"),
                    cutoffTarget,
                    fadeOutSpeed * Time.deltaTime
                    )
                );

            if (_transitionRequested && _image.material.GetFloat("_Cutoff") == cutoffTarget)
            {
                _transitionRequested = false;
                LoadNextScene();
            }
        }
    }

    public void TransitionScene(int levelNum)
    {
        if (_transitionRequested)
        {
            return;
        }

        _levelNum = levelNum;
        _transitionRequested = true;
        _shouldReveal = false;
    }

    private void LoadNextScene()
    {
        switch (_levelNum)
        {
            // 2nd level should lead to the win screen
            case 2:
                Debug.Log("loading win + " + _levelNum);
                GlobalSceneManager.Instance.ChangeScene(LevelScenePaths.WinScene);
                break;
            // 2nd level is the default
            default:
                Debug.Log("loading lv2 + " + _levelNum);
                GlobalSceneManager.Instance.ChangeScene(LevelScenePaths.LevelTwo);
                break;
        }
    }
}
