using UnityEngine;

public class SimpleSpawner : MonoBehaviour
{
    [Header("Prefab & Platzierung")]
    public GameObject prefabToSpawn;
    public Transform spawnPoint;

    [Header("Spawnverhalten")]
    public float respawnDistance = 0.1f;

    private GameObject currentInstance;

    private class RigidbodyState
    {
        public bool isKinematic;
        public bool useGravity;
        public CollisionDetectionMode collisionMode;
    }

    private RigidbodyState savedState;

    void Start()
    {
        SpawnNewInstance();
    }

    void Update()
    {
        if (currentInstance == null) return;

        float dist = Vector3.Distance(transform.position, currentInstance.transform.position);
        float distToSpawn = spawnPoint != null 
            ? Vector3.Distance(spawnPoint.position, currentInstance.transform.position) 
            : dist;

        if (dist > respawnDistance && distToSpawn > respawnDistance)
        {
            // Vor dem Nullsetzen ursprüngliche Werte wiederherstellen
            RestoreRigidbodyValues(currentInstance);

            currentInstance = null;
            SpawnNewInstance();
        }
    }

    void SpawnNewInstance()
    {
        Vector3 spawnPos = spawnPoint != null ? spawnPoint.position : transform.position;
        Quaternion spawnRot = spawnPoint != null ? spawnPoint.rotation : transform.rotation;

        currentInstance = Instantiate(prefabToSpawn, spawnPos, spawnRot);

        Rigidbody rb = currentInstance.GetComponent<Rigidbody>();
        if (rb != null)
        {
            // Ursprüngliche Werte beim ersten Mal merken
            if (savedState == null)
            {
                savedState = new RigidbodyState()
                {
                    isKinematic = rb.isKinematic,
                    useGravity = rb.useGravity,
                    collisionMode = rb.collisionDetectionMode
                };
            }

            // Objekt beim Spawn erst einfrieren
            rb.isKinematic = true;
            rb.useGravity = false;
            rb.velocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }
    }

    private void RestoreRigidbodyValues(GameObject obj)
    {
        if (savedState == null) return;

        Rigidbody rb = obj.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.isKinematic = savedState.isKinematic;
            rb.useGravity = savedState.useGravity;
            rb.collisionDetectionMode = savedState.collisionMode;
        }
    }
}
