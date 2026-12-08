using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ArrowTraps : MonoBehaviour
{
    [SerializeField] private float attackCooldown;
    [SerializeField] private float cooldownTimer;
    [SerializeField] private float fireRate;
    [SerializeField] Transform firepoint;
    [SerializeField] private GameObject[] arrows;
    private bool triggered;


    private int findArrow()
    {
        Debug.Log("void int findarrow  ()");
        for (int i = 0; i < arrows.Length; i++)
        {
            if (!arrows[i].activeInHierarchy)
            {
                Debug.Log("arrow:  " + i);
                return i;
            }
        }
        return -1;
    }

    private void FireArrow()
    {
        cooldownTimer = 0;
        int arrowNo = findArrow();
        Debug.Log("ARRow: " + arrowNo);
        if(arrowNo > -1)
        {
            
            arrows[arrowNo].transform.position = firepoint.position;
            arrows[arrowNo].GetComponent<Arrow>().activateProjectile();

        }
        
    }

    private void Update()
    {
        cooldownTimer += Time.deltaTime;
        RaycastHit2D hit = Physics2D.Raycast(transform.position, Vector2.left);

        if (cooldownTimer > attackCooldown)
        {
            StartCoroutine(fireArrow());
        }
    }
    private IEnumerator fireArrow()
    {
         float i = 0;
            while (i < attackCooldown)
            {
                
                FireArrow();
                yield return new WaitForSeconds(1/fireRate);
                i = (i + 1 / fireRate);

            }
            yield return new WaitForSeconds(cooldownTimer);
        


    }

    
}
