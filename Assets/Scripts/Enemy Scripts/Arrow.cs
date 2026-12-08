using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Arrow : EnemyDamage
{
    [SerializeField] private float speed;
    [SerializeField] private float resetTime;
    private float lifetime;
    public void activateProjectile()
    {
        lifetime = 0;
        gameObject.SetActive(true);
    }

    private void Update()
    {
        float moveSpeed = speed * Time.deltaTime;
        transform.Translate(moveSpeed,0,0);
        lifetime += Time.deltaTime;

        if(lifetime > resetTime) 
        {
            gameObject.SetActive(false);
        }

    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        base.OnTriggerEnter2D(collision);
        gameObject.SetActive(false);
    }
}
