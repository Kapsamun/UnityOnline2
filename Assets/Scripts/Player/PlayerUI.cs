using TMPro;
using Unity.Netcode;
using UnityEngine;

public class PlayerUI : NetworkBehaviour
{
    [SerializeField] private TMP_Text ammoText;
    [SerializeField] private TMP_Text respawnTimerText;

    private PlayerShooting playerShooting;
    private PlayerNetwork playerNetwork;

    private float deathTime;

    private void Awake()
    {
        playerShooting = GetComponent<PlayerShooting>();
        playerNetwork = GetComponent<PlayerNetwork>();
    }

    public override void OnNetworkSpawn()
    {
        if (!IsOwner)
        {
            enabled = false;
            ammoText.gameObject.SetActive(false);
            return;
        }

        if (playerNetwork != null)
        {
            // Подписываемся на события изменения количества патронов и состояния IsAlive
            playerNetwork.Ammo.OnValueChanged += OnAmmoChanged;
            playerNetwork.IsAlive.OnValueChanged += OnIsAliveChanged;
            OnAmmoChanged(0, playerNetwork.Ammo.Value);
        }
    }

    public override void OnNetworkDespawn()
    {
        if (playerNetwork != null && IsOwner)
        {
            playerNetwork.IsAlive.OnValueChanged -= OnIsAliveChanged;
            playerNetwork.Ammo.OnValueChanged -= OnAmmoChanged;
        }
    }

    private void Update()
    {
        if (!IsOwner) return;

        if (playerShooting != null && ammoText != null)
            ammoText.text = $"Rounds: {playerShooting.GetCurrentAmmo()}";


        if ((playerNetwork != null) && (!playerNetwork.IsAlive.Value) && (respawnTimerText != null))
        {
            float elapsed = Time.time - deathTime;
            float remaining = Mathf.Max(0, 3f - elapsed);
            respawnTimerText.text = $"Respawn: {remaining:F1}s";
            if (remaining <= 0) respawnTimerText.text = "";
        }
        else if (respawnTimerText != null)
        {
            respawnTimerText.text = "";
        }
    }

    private void OnIsAliveChanged(bool prev, bool next)
    {
        if (!next)
            deathTime = Time.time;
    }

    private void OnAmmoChanged(int oldValue, int newValue)
    {
        if (ammoText != null)
            ammoText.text = $"Rounds: {newValue}";
    }
}