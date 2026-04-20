using System.Collections;
using System.Collections.Generic;
using Unity.Burst.CompilerServices;
using UnityEngine;
using UnityEngine.UIElements;

public class SpawnerScript : MonoBehaviour
{
    public static SpawnerScript instance;
    public GameObject groundPrefab;
    public GameObject dogPrefab;

    public GameObject diamondPrefab;
    private float _groundYDistance = 3.3f;
    private float _currentYPosition;


    [Range(-1f, 1f)]
    public float _diamondSpawnChance = 0.3f; // Chance to spawn a diamond on the ground
    [Range(-1f, 1f)]
    public float dogSpawnChance = 0.5f; // Chance to spawn a dog on the ground


    public float dogSpawnHeightOffset = 0.5f; // Vertical offset for spawning the dog above the ground
    public float _diamondSpawnHeightOffset = 1f; // Vertical offset for spawning the diamond above the ground

    public float __distanceWithDog = 1.5f; 

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        SpawnInitialGrounds();

    }

    private void Update()
    {

    }//Update

    private void SpawnInitialGrounds()
    {
        for (int i = 0; i < 5; i++)
        {
            SpawnNewGrounds();

        }
    }

    public void SpawnNewGrounds()
    {
        _currentYPosition += _groundYDistance;
        GameObject newPlatform = Instantiate(groundPrefab, new Vector3(0, _currentYPosition, 0), Quaternion.identity);

        bool shouldSpawnDog = Random.value < dogSpawnChance;
        bool shouldSpawnDiamond = Random.value < _diamondSpawnChance;

        float? dogXPosition = null;

        if (shouldSpawnDog)
        {
            dogXPosition = SpawnDogOnGround(newPlatform);
        }

        if (shouldSpawnDiamond)
        {
            SpawnDiamondOnGround(newPlatform, dogXPosition);
        }

        // if (Random.value < dogSpawnChance)
        // {
        //     SpawnDogOnGround(newPlatform);
        // }

        // if (Random.value < _diamondSpawnChance)
        // {
        //     SpawnDiamondOnGround(newPlatform);
        // }
    }//SpawnNewGrounds

    private float SpawnDogOnGround(GameObject ground)
    {
        BoxCollider2D groundCollider = ground.GetComponent<BoxCollider2D>();
        float halfWidth = groundCollider != null ? (groundCollider.size.x * ground.transform.localScale.x) / 2f : 2.5f;

        float randomX = Random.Range(-halfWidth + 0.8f, halfWidth - 0.8f);

        Vector3 dogPosition = new Vector3(ground.transform.position.x + randomX, ground.transform.position.y + dogSpawnHeightOffset, 0);
        GameObject dog = Instantiate(dogPrefab, dogPosition, Quaternion.identity);

        if (dog.TryGetComponent<SpriteRenderer>(out var sr))
        {
            sr.flipX = Random.value < 0.5f; // Randomly flip the dog sprite horizontally
        }

        return dogPosition.x; // ← return world X so diamond can avoid it

    }

    private void SpawnDiamondOnGround(GameObject ground, float? dogXPosition = null)
    {
        BoxCollider2D groundCollider = ground.GetComponent<BoxCollider2D>();
        float halfWidth = groundCollider != null ? (groundCollider.size.x * ground.transform.localScale.x) / 2f : 2.5f;

        float randomX = Random.Range(-halfWidth + 0.8f, halfWidth - 0.8f);

        // Vector3 diamondPosition = new Vector3(ground.transform.position.x + randomX, ground.transform.position.y + _diamondSpawnHeightOffset, 0);
        // Instantiate(diamondPrefab, diamondPosition, Quaternion.identity);

        if (dogXPosition.HasValue)
        {
            float dogOffserFromCenter = dogXPosition.Value - ground.transform.position.x;
            float minDist = Mathf.Max(__distanceWithDog, 1.2f); // Ensure a minimum distance of 0.8f from the dog

            if (Random.value < 0.5f && dogOffserFromCenter - minDist > -halfWidth - 0.8f)
            {
                randomX = Random.Range(-halfWidth + 0.8f, dogOffserFromCenter - minDist);
            }
            else if (dogOffserFromCenter + minDist < halfWidth - 0.8f)
            {
                randomX = Random.Range(dogOffserFromCenter + minDist, halfWidth - 0.8f);
            }
            else
            {
                randomX = Random.Range(-halfWidth + 0.8f, halfWidth - 0.8f); // Fallback to full range if dog is too close to the edges
            }
        
        }
        else
        {
            randomX = Random.Range(-halfWidth + 0.8f, halfWidth - 0.8f);
        }

        Vector3 diamondPosition = new Vector3(ground.transform.position.x + randomX, ground.transform.position.y + _diamondSpawnHeightOffset, 0);

        Instantiate(diamondPrefab, diamondPosition, Quaternion.identity);
    }




}//class
