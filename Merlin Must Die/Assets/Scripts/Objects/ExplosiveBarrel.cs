using System.Collections;
using UnityEngine;

public class ExplosiveBarrel : MonoBehaviour
{
    [SerializeField] private GameObject explosion;
    [SerializeField] private AudioClip igniteSound;
    
    private SpriteFlash _flashComp;

    void Awake()
    {
        _flashComp = GetComponent<SpriteFlash>();
    }
    
    void OnTriggerEnter2D(Collider2D other)
    {
        if(other.GetComponent<DamageObject>())
        {
            StartCoroutine("Explode");
        }
    }

    private IEnumerator Explode()
    {
        _flashComp.enabled = true;
        _flashComp.Flash();
        AudioSource.PlayClipAtPoint(igniteSound, transform.position);
        yield return new WaitForSeconds(igniteSound.length);
        Instantiate(explosion,  transform.position, transform.rotation);
        Destroy(gameObject);
    }
}
