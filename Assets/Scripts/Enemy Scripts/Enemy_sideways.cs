using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Enemy_sideways : MonoBehaviour
{
    [SerializeField] private float damage;
    [SerializeField] private float speed;
    [SerializeField] private float distance;
    [SerializeField] private GameObject target;

    private float leftEdge;
    private float rightEdge;
    private bool movingLeft;
    private void Awake()
    {
        leftEdge = target.transform.position.x - distance;
        rightEdge = target.transform.position.x + distance;

    }

    private void Update()
    {
        
        if (movingLeft)
         {
             if(target.transform.position.x > leftEdge)
             {
                 target.transform.position = new Vector3(target.transform.position.x - speed * Time.deltaTime , target.transform.position.y , target.transform.position.z);
             }
             else
             {
                 movingLeft = false;
             }
         }


         else
         {
             if (transform.position.x < rightEdge)
             {
                 target.transform.position = new Vector3(target.transform.position.x + speed * Time.deltaTime, target.transform.position.y, target.transform.position.z);
             }
             else
             {
                 movingLeft = true;
             }
         }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.tag == "Player")
        {
            collision.GetComponent<HealthScript>().takeDamage(damage);
        }
    }
}
