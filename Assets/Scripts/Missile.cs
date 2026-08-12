using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Missile : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag != "Invader" && collision.tag != "BossShip")
        {
            if (collision.tag == "Player")
            {
                gameObject.SetActive(false);
                collision.gameObject.SetActive(false); 
            }
            else
            {
                gameObject.SetActive(false);
            }
        }
    }
}