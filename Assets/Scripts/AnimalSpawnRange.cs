using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class AnimalSpawnRange : MonoBehaviour
{
    public List<GameObject> animals;
    public Collider mapCollider;
    public int animalCount = 200;
    public float spawnHeight = 100f;
    public LayerMask groundLayer;
    public float maxSlopeAngle = 10.0f;

    void Start()
    {
        SpawnAnimals();
    }

    void Update()
    {

    }

    void SpawnAnimals()
    {
        Bounds bound = mapCollider.bounds;

        int spawned = 0;
        int attempts = 0;

        while (spawned < animalCount && attempts < animalCount * 1000)
        {
            attempts++;

            float x = Random.Range(bound.min.x, bound.max.x);
            float z = Random.Range(bound.min.z, bound.max.z);

            Vector3 rayOrigin = new Vector3(x, bound.max.y + spawnHeight, z);

            if (Physics.Raycast(rayOrigin, Vector3.down, out RaycastHit hit, 100, groundLayer))
            {
                if (hit.collider == mapCollider)
                {
                    float slopeAngle = Vector3.Angle(hit.normal, Vector3.up);

                    if (slopeAngle > maxSlopeAngle)
                    {
                        continue;
                    }

                    Vector3 spawnPos = hit.point + hit.normal * 0.2f;

                    GameObject animalPrefab = animals[UnityEngine.Random.Range(0, animals.Count)];
                    Instantiate(animalPrefab, spawnPos, Quaternion.identity);
                    spawned++;

                }
            }
        }
    }
}
