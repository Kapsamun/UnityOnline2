using Unity.Netcode;
using UnityEngine;

public class PlayerDeathVisuals : NetworkBehaviour
{
    [SerializeField] private GameObject model;
    [SerializeField] private GameObject ui;
    [SerializeField] private GameObject alivePanel;

    private PlayerNetwork playerNetwork;

    private void Awake()
    {
        playerNetwork = GetComponent<PlayerNetwork>();
        model = gameObject;
    }

    public override void OnNetworkSpawn()
    {
        if (playerNetwork != null)
        {
            playerNetwork.IsAlive.OnValueChanged += OnIsAliveChanged;
            OnIsAliveChanged(false, playerNetwork.IsAlive.Value);
        }
    }

    public override void OnNetworkDespawn()
    {
        if (playerNetwork != null)
            playerNetwork.IsAlive.OnValueChanged -= OnIsAliveChanged;
    }

    private void OnIsAliveChanged(bool prev, bool next)
    {
        if (model != null)
        {
            model.GetComponent<MeshRenderer>().enabled = next;
            ui.SetActive(next);
            alivePanel.SetActive(!next);
        }
    }
}