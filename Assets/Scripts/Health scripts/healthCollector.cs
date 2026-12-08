using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NewBehaviourScript : MonoBehaviour
{
    [SerializeField] private float healthValue;
    [SerializeField] GameObject target;
    BoxCollider2D boxcollider;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.tag == "Player")
        {
            Debug.Log("Collision with Player");
            collision.GetComponent<HealthScript>().addHealth(healthValue);
            gameObject.SetActive(false);
        }
    }

    
}
