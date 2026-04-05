using Unity.Netcode;
using UnityEngine;

public class HealthPickup : NetworkBehaviour
{
    [SerializeField] private int healAmount = 25;

    private PickupManager pickUpManager;
    private Vector3 spawnPosition;

    /// <summary>
    /// Метод инициализации
    /// </summary>
    public void SetUp(PickupManager manager)
    {
        pickUpManager = manager;
        spawnPosition = transform.position;
    }

    // Сработает при подборе пикапа аптечки (у аптечки BoxCollider is trigger)
    private void OnTriggerEnter(Collider other)
    {
        if (!IsServer)
            return;

        PlayerNetwork player = other.GetComponent<PlayerNetwork>();
        if (player == null)
            return;

        if (!player.IsAlive.Value)
            return;

        if (player.HP.Value >= 100)
            return;

        player.HP.Value = Mathf.Min(100, player.HP.Value + healAmount);

        pickUpManager.OnPickedUp(spawnPosition);
        NetworkObject.Despawn(destroy: true);
    }
}