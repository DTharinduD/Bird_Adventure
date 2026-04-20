using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GroundScript : MonoBehaviour
{
    private void Update()
    {
        DeactivateGrounds();
    }

    private void DeactivateGrounds()
    {
        if (transform.position.y < Camera.main.transform.position.y - 9f)
        {
            SpawnerScript.instance.SpawnNewGrounds();
            Destroy(this.gameObject);
        }
    }
}//class
