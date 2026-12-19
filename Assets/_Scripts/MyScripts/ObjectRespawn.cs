using UnityEngine;

public class ObjectRespawn : MonoBehaviour
{
    [Header("Prefab to Spawn")]
    public GameObject Prefab;

    [Header("Spawn Settings")]
    public Transform spawnPoint;
    public float spawnCooldown = 2f;
    public float RespawnDistance = 5f;

    public LayerMask spawnCheckLayer; //Layer for spawned Objects

    private float lastSpawnTime;

    void Start()
    {
        if (spawnPoint == null)
        {
            Debug.Log(this.gameObject.name + " has no spawnPoint assigned!");
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            TrySpawn();
        }
    }

    private void TrySpawn()
    {
        if (Prefab == null)
        {
            Debug.Log(this.gameObject.name + " has no Prefab assigned!");
            return;
        }

        if (Time.time - lastSpawnTime < spawnCooldown)
        {
            return; // if cooldown hasn't ended, return.
        }

        // Physics.OverlapSphere(
        // position,    Center of the sphere.
        // radius,      Radius of the sphere.
        // layermask)   Optional mask to include/exclude layers.
        //
        // Returns a Collder[] containing all colliders touching or inside the sphere
        Collider[] nearbyObjects = Physics.OverlapSphere(spawnPoint.position, RespawnDistance, spawnCheckLayer);

        //if no collider in the designated layer overlaps with the spawnPoint's
        //declared radius, number of elements in the Collider Array(i.e. Length) is 0.
        if (nearbyObjects.Length == 0)
        {
            Instantiate(Prefab, spawnPoint.position, spawnPoint.rotation);
        }
        else
        {
            return;
        }

        lastSpawnTime = Time.time;
    }
}
