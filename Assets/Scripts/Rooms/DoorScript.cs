using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DoorScript : MonoBehaviour
{

    [SerializeField] Transform prevRoom;
    [SerializeField] Transform nextRoom;
    [SerializeField] camerMoveScript cam;


    private void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.tag == "Player")
        {
            if(collision.transform.position.x > transform.position.x) 
            {
                cam.moveToNewRoom(nextRoom);
                
                nextRoom.GetComponent<Room1>().ActivateRoom(false);
                prevRoom.GetComponent<Room1>().ActivateRoom(true);

            }
            else 
            { 
                cam.moveToNewRoom(prevRoom);
                prevRoom.GetComponent <Room1>().ActivateRoom(true);
                nextRoom.GetComponent <Room1>().ActivateRoom(false);
            }
        }
    }
}
