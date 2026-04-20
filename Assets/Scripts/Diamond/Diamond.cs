using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Diamond : MonoBehaviour
{
   
   private GameObject _player;
    private void Update()
    {
        DiactivateDiamond();
    }

    private void DiactivateDiamond()
    {
        if (transform.position.y < Camera.main.transform.position.y - 9f)
        {
            Destroy(this.gameObject);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            BirdScript _birdScript = collision.GetComponent<BirdScript>();

            // Handle player collision with the diamond (e.g., increase score, play sound, etc.)

            if (_birdScript != null)
            {
                _birdScript.IncreaseScore(10); // Example score increase amount
            }
            Destroy(this.gameObject); // Destroy the diamond after collection
        }
    }
}//class
