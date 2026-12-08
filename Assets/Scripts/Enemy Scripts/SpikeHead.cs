using System.Collections;
using UnityEditor;
using UnityEngine;

public class SpikeHead : EnemyDamage
{
    private Vector3 destination;
    [Header("Spike-Head attributes")]
    [SerializeField] private float speed;
    [SerializeField] private float range;
    [SerializeField] private float cooldownTime;
    [SerializeField] private LayerMask layerMask;
    private float timer;

    private bool attacking;

    private Vector3[] direction = new Vector3[4];

    private void OnEnable()
    {
        Stop();
    }
    private void Update()
    {
        //move spikehead to position when attacking
        if(attacking)
        {
            transform.Translate(destination * Time.deltaTime * speed);
        }
        else
        {
            timer += Time.deltaTime;
            if(timer > cooldownTime)
            {
                checkForPlayer();
            }
        }
    }

    private void checkForPlayer()
    {
        calculateDirection();
        //check if spike sees spike
        for(int i =0; i < direction.Length; i++)
        {
            Debug.DrawRay(transform.position, direction[i], Color.magenta);
            RaycastHit2D hit = Physics2D.Raycast(transform.position, direction[i],range,layerMask);

            if (!attacking && hit.collider != null)
            {
                attacking = true;
                destination = direction[i];
                timer = 0;
            }
        }

        
    }
    private void calculateDirection()
    {
        direction[0] = transform.right * range;
        direction[1] = - transform.right * range;
        direction[2] = transform.up * range;
        direction[3] = - transform.up * range;
    }


    private void OnTriggerEnter2D(Collider2D collision)
    {
        base.OnTriggerEnter2D (collision);
        Stop();

    }

    private void Stop()
    {
        destination = transform.position;//set direction to starting point
        attacking = false;
    }
}
