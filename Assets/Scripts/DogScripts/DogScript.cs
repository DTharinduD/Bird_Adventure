using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEditor.Build;
using UnityEngine;

public class DogScript : MonoBehaviour
{
    private GameObject _player;
    void Update()
    {
        DeactivateDogs();
    }

    private void DeactivateDogs()
    {
        if (transform.position.y < Camera.main.transform.position.y - 9f)
        {
            Destroy(this.gameObject);
        }
    }

    private void OnTriggerEnter2D(Collider2D target)
    {
        if (target.CompareTag("Player"))
        {
            //player hits the dog, deal damage to the player
            
            BirdScript _birdScript = target.GetComponent<BirdScript>();

            if (_birdScript != null)
            {
                _birdScript.DealDamage(25); // Example damage amount
            }
        }
    }
}//class
