using UnityEngine;
using UnityEngine.UI;


public class SceneTransitionController : MonoBehaviour
{

    /// <summary>
    /// Level manager within the scene
    /// </summary>
    [SerializeField] private LevelManager sceneLevelManager;
    [SerializeField] private float transitionSpeed = 2.0f;
    private Image _image;

    private bool _shouldReveal = false;

    public bool ShouldReveal { get => _shouldReveal; set => _shouldReveal = value; }


    void Awake()
    {
        _image = GetComponent<Image>();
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
                    0.1f - _image.material.GetFloat("_Smoothing"),
                    transitionSpeed * Time.deltaTime
                    )
                );
        }
    }
}
