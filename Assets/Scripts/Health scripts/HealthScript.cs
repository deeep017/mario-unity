using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
public class HealthScript : MonoBehaviour
{
    [Header ("Health")]
    [SerializeField] private float startingHealth;
    [SerializeField] private float maxHealth;

    private Animator animator;
    private bool dead;
    public float currentHealth{ get; private set; }

    [Header("iFrames")]
    [SerializeField] private float iFramesDuration;
    [SerializeField] private int noOfFlashes;
    private SpriteRenderer spriteRend;

    private void Awake() 
    {
        currentHealth = startingHealth ;
        animator = GetComponent<Animator>();
        spriteRend = GetComponent<SpriteRenderer>();
    }
    public void takeDamage(float _damage)
    {
        currentHealth = Mathf.Clamp(currentHealth - _damage, 0, maxHealth);

        if(currentHealth>0)
        {
            animator.SetTrigger("hurt");
            //iFrames

            StartCoroutine(Invulnerability());

        }
        else
        {   
            if(!dead)
            {
                animator.SetTrigger("die");
                GetComponent<playerMoveScript>().enabled = false;
                dead = true;
            }
            
        }
    }
    public void addHealth(float health)
    {
        Debug.Log("Adding Health: " + health);
        currentHealth = Mathf.Clamp(currentHealth+health,0,maxHealth);
        /*if(currentHealth < maxHealth ) 
        {
            animator.SetTrigger("heal");
        }*/
        
    }

    private IEnumerator Invulnerability()
    {
        Physics2D.IgnoreLayerCollision(8, 9,true);
        //invulnerability duration
        for (int i = 0; i < noOfFlashes; i++)
        {
            spriteRend.color = new Color(1, 0, 0, 0.5f);
            yield return new WaitForSeconds(iFramesDuration/noOfFlashes);
            spriteRend.color = Color.white;
            yield return new WaitForSeconds(iFramesDuration/noOfFlashes);

        }
        Physics2D.IgnoreLayerCollision(8, 9, false);
    }


}
