using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FireTrap : MonoBehaviour
{
    [SerializeField] private float damage;

    [Header ("FireUp timers")]
    [SerializeField] private float activationDelay;
    [SerializeField] private float activationTime;

    Animator Animator;
    SpriteRenderer spriteRenderer;

    private bool triggered;
    private bool active;
    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        Animator = GetComponent<Animator>();
    }


    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "Player")
        {
            if (!triggered)
            {
                StartCoroutine(ActivateFiretrap());
            }
            if(active)
            {
                collision.GetComponent<HealthScript>().takeDamage(damage);
            }
        }
    }

    private IEnumerator ActivateFiretrap()
    {
        triggered = true;
        
        yield return new WaitForSeconds(activationTime);
        Animator.SetTrigger("triggered");
        active = true;
        
        yield return new WaitForSeconds(activationDelay);
        Animator.ResetTrigger("triggered");

        active = false;
        triggered = false;
    }
}
