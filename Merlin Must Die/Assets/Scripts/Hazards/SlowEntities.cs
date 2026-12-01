using System;
using UnityEngine;

public class SlowEntities : MonoBehaviour
{
    [SerializeField] private Collider2D _slowArea;
    [SerializeField] private float _slowMult;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            GameManager.Player.AddSpeedMultiplier(_slowMult);

        }
        if (collision.gameObject.CompareTag("Enemy"))
        {
            collision.GetComponent<Wander_Enemy>().AddSpeedMultiplier(_slowMult);
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            GameManager.Player.RemoveSpeedMultiplier(_slowMult);
        }
        if (collision.gameObject.CompareTag("Enemy"))
        {
            collision.GetComponent<Wander_Enemy>().RemoveSpeedMultiplier(_slowMult);
        }
    }
}
