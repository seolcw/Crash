using UnityEngine;

public class CoinSpawnRange : MonoBehaviour
{
    public GameObject coinPrefab;
    public Collider mapCollider;
    public int coinCount = 200;
    public float spawnHeight = 100f;
    public LayerMask groundLayer;
    public float maxSlopeAngle = 10.0f;

    void Start()
    {
        SpawnCoins();
    }

    void SpawnCoins()
    {
        Bounds bound = mapCollider.bounds;

        int spawned = 0;
        int attempts = 0;

        while(spawned < coinCount && attempts < coinCount * 1000)
        {
            attempts++;

            float x = Random.Range(bound.min.x, bound.max.x);
            float z = Random.Range(bound.min.z, bound.max.z);

            Vector3 rayOrigin = new Vector3(x, bound.max.y + spawnHeight, z);

            if(Physics.Raycast(rayOrigin, Vector3.down, out RaycastHit hit, 50, groundLayer))
            {
                if(hit.collider == mapCollider)
                {
                    float slopeAngle = Vector3.Angle(hit.normal, Vector3.up);

                    if(slopeAngle > maxSlopeAngle)
                    {
                        continue;
                    }

                    Vector3 spawnPos = hit.point + hit.normal * 2.0f;

                    Instantiate(coinPrefab, spawnPos, Quaternion.identity);
                    spawned++;
                }
            }
        }
    }
}
