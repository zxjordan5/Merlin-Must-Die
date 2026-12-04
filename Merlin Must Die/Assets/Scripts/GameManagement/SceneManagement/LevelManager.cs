using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.SceneManagement;

public class LevelManager : MonoBehaviour
{
    [SerializeField] public GameObject enemyParent;
    //[SerializeField] public GameObject LevelEndBox;

    /// <summary>
    /// Particles that will be at the end of the level. 
    /// Destroyed when all enemies in the level are defeated
    /// </summary>
    [SerializeField] private ParticleSystem fogBarrier;

    /// <summary>
    /// Fog particles that fade after a few seconds. Disables itself automatically
    /// </summary>
    [SerializeField] private ParticleSystem fadingFogParticles;

    /// <summary>
    /// Controls scene transition visuals. Retrieved from the GameManager if it exists in the current scene.
    /// Otherwise, its value is set in the editor
    /// </summary>
    [SerializeField] private SceneTransitionController sceneTransitionController;

    private GameObject _grimoireUi;
    private GameObject _proceedTextPrefab;
    private GameObject _proceedText;
    private int _levelNum;

    // ***** EVENT SETUP ***** // 
    private void OnEnable()
    {
        _levelNum = 0;
        // Set up enemy death event listeners
        if (enemyParent)
        {
            Wander_Enemy[] enemies = enemyParent.GetComponentsInChildren<Wander_Enemy>();
            foreach (Wander_Enemy enemy in enemies)
            {
                enemy.OnEnemyDeath += EnemyDeath;
            }
        }

        // Fog particle setup
        fogBarrier.gameObject.SetActive(true);
        fadingFogParticles.gameObject.SetActive(false);

        _grimoireUi = GameObject.Find("GrimoireUI");
        if (!_grimoireUi) { Debug.LogError("GrimoireUI not found!"); }

        StartCoroutine(LoadUIComponents());

        if (GameManager.Instance != null)
        {
            // A game manager exists, we should retrieve the scene controller from here
            sceneTransitionController = GameManager.SceneTransitionController;
        }

    }

    /// <summary>
    /// Event that is called when an enemy dies
    /// </summary>
    private void EnemyDeath(Wander_Enemy enemy)
    {
        // Reset event dependency (needed to prevent errors when replaying levels)
        enemy.OnEnemyDeath -= EnemyDeath;
        Destroy(enemy.gameObject);

        StartCoroutine(CheckRemainingChildren());
    }

    protected void OnTriggerEnter2D(Collider2D collision)
    {
        Debug.Log("Collided");
        // Checks if all enemies are dead before moving onto the next level
        if (enemyParent.transform.childCount == 0)
        {
            // switching scenes based on what level we're in
            // TODO: THIS SHOULD ABSOLUTELY BE CHANGED TO A BETTER SYSTEM IN THE FUTURE
            switch(GlobalSceneManager.Instance.CurrentScene)
            { 
                case LevelScenePaths.LevelOne:
                    StartCoroutine(sceneTransitionController.TransitionToScene(LevelScenePaths.LevelTwo));
                    break;
                case LevelScenePaths.LevelTwo:
                    StartCoroutine(sceneTransitionController.TransitionToScene(LevelScenePaths.WinScene));
                    break;
                // Add any testing scenes here as needed as their own case. DO NOT PUSH TESTING SCENES TO PROD
                default:
                    break;
            }
        }

    }

    public void OnClick()
    {
        string scenePath;
        switch (GlobalSceneManager.Instance.CurrentScene)
        {
            // Main menu is the default
            default:
                Debug.Log("loading lv1 " + _levelNum);
                _levelNum = 0;
                scenePath = LevelScenePaths.LevelOne;
                break;
            // GameOver & Win screens both lead to the Main menu
            case LevelScenePaths.GameOverScene:
            case LevelScenePaths.WinScene:
                scenePath = LevelScenePaths.MainMenuScene;
                break;
        }

        StartCoroutine(sceneTransitionController.TransitionToScene(scenePath));
    }

    IEnumerator CheckRemainingChildren()
    {
        // We need to wait for the end of the frame after the child has
        // been deleted because unity caches childCount until the next frame
        yield return new WaitForEndOfFrame();

        if (enemyParent.transform.childCount == 0)
        {
            // Enemies are all defeated
            // Spawn proceed text
            _proceedText = Instantiate(_proceedTextPrefab, _grimoireUi.transform, false);
            TextMeshProUGUI proceedTmpComp = _proceedText.GetComponentInChildren<TextMeshProUGUI>();
            StartCoroutine(Globals.FadeInAndFadeOutText(0.5f, 3.0f, 1.0f, proceedTmpComp));

            _levelNum++;

            // Fade away and disable fog particles
            fogBarrier.gameObject.SetActive(false);
            fadingFogParticles.gameObject.SetActive(true);
            fadingFogParticles.Play();
        }
    }

    IEnumerator LoadUIComponents()
    {
        AsyncOperationHandle<GameObject> handleProceedText = Addressables.LoadAssetAsync<GameObject>("ProceedTextPopup");
        yield return handleProceedText;
        if (handleProceedText.Status == AsyncOperationStatus.Succeeded)
        {
            _proceedTextPrefab = handleProceedText.Result.gameObject;
        }
    }

    IEnumerator DestroyTextAfterWait(float delayInSeconds)
    {
        // Pauses the coroutine for the specified number of seconds
        yield return new WaitForSeconds(delayInSeconds);
        Destroy(_proceedText);
    }

    void OnDisable()
    {
        // Ensure that the text prefab is destroyed if the scene changes
        if (_proceedText) { Destroy(_proceedText); }
    }

    IEnumerator Wait(float delayInSeconds)
    {
        // Pauses the coroutine for the specified number of seconds
        yield return new WaitForSeconds(delayInSeconds);
    }
}


/// <summary>
/// EXAMPLE class for a button that when clicked, loads a scene
/// Keeping it here so I can delete the script without fear
/// </summary>
/*public class StartGameButton : MonoBehaviour
{
    LevelScenePaths _levelScenePathsInstance;

    public void OnClick()
    {
        // MUST create an instance of the LevelScenePaths ScriptableObject to access its data
        _levelScenePathsInstance = ScriptableObject.CreateInstance<LevelScenePaths>();
        GlobalSceneManager.Instance.ChangeScene(LevelScenePaths.LevelOne);
    }
}*/
