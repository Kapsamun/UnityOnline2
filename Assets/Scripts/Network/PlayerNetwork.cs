using Unity.Collections;
using Unity.Netcode;
using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class PlayerNetwork : NetworkBehaviour
{
    // Ќик должен быть виден всем клиентам, но мен€ть его может только сервер.
    public NetworkVariable<FixedString32Bytes> Nickname = new(
        default,
        NetworkVariableReadPermission.Everyone,
        NetworkVariableWritePermission.Server
    );

    // HP тоже читает каждый клиент, но измен€етс€ только на сервере.
    public NetworkVariable<int> HP = new(
        100,
        NetworkVariableReadPermission.Everyone,
        NetworkVariableWritePermission.Server
    );

    public NetworkVariable<bool> IsAlive = new(
        true,
        NetworkVariableReadPermission.Everyone,
        NetworkVariableWritePermission.Server
    );

    public NetworkVariable<int> Ammo = new(
        10,
        NetworkVariableReadPermission.Everyone,
        NetworkVariableWritePermission.Server
    );

    [SerializeField] private List<Transform> spawnPoints;

    public override void OnNetworkSpawn()
    {
        if(spawnPoints == null || spawnPoints.Count == 0)
        {
            spawnPoints = new List<Transform>();

            // «аполн€ем точки спавна (находим объекты с тегом Respawn (этот тег на точках спавна))
            GameObject[] respawnObjects = GameObject.FindGameObjectsWithTag("Respawn");
            foreach (GameObject point in respawnObjects)
                spawnPoints.Add(point.transform);
        }

        // ѕодписываемс€ на событи€
        HP.OnValueChanged += OnHpChanged;
        IsAlive.OnValueChanged += OnIsAliveChanged;

        // ”станавливаем позицию на сервере
        if (IsServer)
        {
            Ammo.Value = 10;

            if (spawnPoints.Count > 0)
            {
                // ¬ыбор рандомной точки спавна из списка
                int index = Random.Range(0, spawnPoints.Count);
                transform.position = spawnPoints[index].position;
            }
            else
            {
                transform.position = Vector3.zero;
            }
        }

        if (IsOwner)
        {
            // “олько владелец отправл€ет на сервер свой локально введенный ник.
            SubmitNicknameServerRpc(ConnectionUI.PlayerNickname);
        }

        if (OwnerClientId != 0)
            transform.Rotate(Vector3.up, 180);
    }

    public override void OnNetworkDespawn()
    {
        HP.OnValueChanged -= OnHpChanged;
        IsAlive.OnValueChanged -= OnIsAliveChanged;
    }

    /// <summary>
    /// ћетод, срабатывающий при изменении HP
    /// </summary>
    private void OnHpChanged(int prev, int next)
    {
        // “олько сервер запускает цикл смерти
        if (!IsServer) return;

        if (next <= 0 && IsAlive.Value)
        {
            IsAlive.Value = false;
            StartCoroutine(RespawnRoutine());
        }
    }

    /// <summary>
    /// ћетод, срабатывающий при изменении состо€ни€ isAlive игрока
    /// </summary>
    private void OnIsAliveChanged(bool prev, bool next)
    {
        if (next == false)
            SetActivePlayer(false);
        else
            SetActivePlayer(true);
    }

    private void SetActivePlayer(bool isActive)
    {
        CharacterController controller = GetComponent<CharacterController>();

        if (controller != null)
            controller.enabled = isActive;
    }

    private IEnumerator RespawnRoutine()
    {
        yield return new WaitForSeconds(3f);

        // ¬ыбрать случайную точку респавна
        int idx = Random.Range(0, spawnPoints.Count);
        Vector3 newPosition = spawnPoints[idx].transform.position;

        TPPlayerClientRpc(newPosition);

        // —брасываем значени€ до значений по умолчанию
        HP.Value = 100;
        Ammo.Value = 10;
        IsAlive.Value = true;
    }

    [ClientRpc]
    private void TPPlayerClientRpc(Vector3 spawnPosition)
    {
        if (IsOwner)
            transform.position = spawnPosition;
    }


    [ServerRpc(RequireOwnership = false)]
    private void SubmitNicknameServerRpc(string nickname)
    {
        // —ервер нормализует ник и записывает итоговое значение в NetworkVariable.
        string safeValue = string.IsNullOrWhiteSpace(nickname) ? $"Player_{OwnerClientId}" : nickname.Trim();
        if (safeValue.Length > 31) safeValue = safeValue.Substring(0, 31);
        Nickname.Value = new FixedString32Bytes(safeValue);
    }
}