using Unity.Netcode;
using UnityEngine;
using System.Collections;

public class PickupManager : MonoBehaviour
{
    [SerializeField] private GameObject healthPickUpPrefab;
    [SerializeField] private Transform[] spawnPoints;
    [SerializeField] private float respawnDelay = 10f;

    private bool spawned = false;

    private void Update()
    {
        if ((!spawned) && (NetworkManager.Singleton != null) && NetworkManager.Singleton.IsServer)
        {
            spawned = true;
            SpawnAll();
        }
    }

    private void SpawnAll()
    {
        foreach (Transform point in spawnPoints)
            SpawnPickup(point.position);
    }

    public void OnPickedUp(Vector3 position)
    {
        StartCoroutine(RespawnAfterDelay(position));
    }

    private IEnumerator RespawnAfterDelay(Vector3 position)
    {
        yield return new WaitForSeconds(respawnDelay);
        SpawnPickup(position);
    }

    private void SpawnPickup(Vector3 position)
    {
        GameObject go = Instantiate(healthPickUpPrefab, position, Quaternion.identity);
        HealthPickup pickup = go.GetComponent<HealthPickup>();
        pickup.SetUp(this);
        go.GetComponent<NetworkObject>().Spawn();
    }
}