using System.Collections;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

/// <summary>
/// Halves an enemy's current velocity and movement speed for the effect's duration.
/// </summary>
public class Wet : StatusEffect
{
    private const float MovementSpeedMultiplier = 0.5f;
    
    private void Awake()
    {
        StartCoroutine(LoadParticleEffects());
    }
    protected override void Start()
    {
        base.Start();
        effectDuration = 5.0f;

        // Set enemy movement speed multiplication
        if (_enemy)
        {
            _enemy.AddSpeedMultiplier(MovementSpeedMultiplier);
        }

        // Ensure enemy and rigidbody velocity remains consistent
        if (_enemy && _rb)
        {
            _rb.linearVelocity *= MovementSpeedMultiplier;
        }
    }

    private void OnDestroy()
    {
        if (_enemy)
        {
            _enemy.RemoveSpeedMultiplier(MovementSpeedMultiplier);
        }
    }

    protected override IEnumerator LoadParticleEffects()
    {
        AsyncOperationHandle<GameObject> handleShockedParticles = Addressables.LoadAssetAsync<GameObject>("WetParticles");
        yield return handleShockedParticles;
        if (handleShockedParticles.Status == AsyncOperationStatus.Succeeded)
        {
            effectParticlesObj = handleShockedParticles.Result.gameObject;
            Debug.Log(effectParticlesObj.name);
        }

        _instantiatedParticleObjRef = Instantiate(effectParticlesObj, _enemy.transform, false).gameObject;
    }
}
