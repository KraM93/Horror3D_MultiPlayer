using Unity.Netcode;
using UnityEngine;

public class PlayerSpawner : NetworkBehaviour
{
    [Header("Префаб игрока")]
    [SerializeField] private GameObject PlayerPrefab;           // ← перетащи сюда свой префаб игрока в инспекторе

    [Header("Позиция спавна (для теста)")]
    [SerializeField] private Vector3 defaultSpawnPosition = new Vector3(0, 5f, 0);  // 5 метров вверх, чтобы не проваливался

    public override void OnNetworkSpawn()
    {
        if (!IsServer) return;  // спавн только на сервере (хосте)

        Debug.Log("[Spawner] Сервер запущен — готов спавнить игроков");

        // Спавним хоста сразу
        SpawnPlayer(NetworkManager.ServerClientId);

        // Подписываемся на подключение других клиентов
        NetworkManager.Singleton.OnClientConnectedCallback += OnClientConnected;
    }

    private void OnClientConnected(ulong clientId)
    {
        Debug.Log($"[Spawner] Новый клиент подключился: {clientId}");
        SpawnPlayer(clientId);
    }

    private void SpawnPlayer(ulong clientId)
    {
        if (PlayerPrefab == null)
        {
            Debug.LogError("[Spawner] Префаб игрока НЕ назначен!");
            return;
        }

        // Создаём экземпляр игрока
        GameObject playerInstance = Instantiate(
            PlayerPrefab,
            defaultSpawnPosition,           // ← здесь можно сделать рандом или точки спавна
            Quaternion.identity
        );

        // Получаем NetworkObject
        NetworkObject netObj = playerInstance.GetComponent<NetworkObject>();
        if (netObj == null)
        {
            Debug.LogError("[Spawner] У префаба игрока нет NetworkObject!");
            Destroy(playerInstance);
            return;
        }

        // Спавним как объект игрока (это важно!)
        netObj.SpawnAsPlayerObject(clientId, true);

        Debug.Log($"[Spawner] Игрок успешно заспавнен для клиента {clientId} на позиции {defaultSpawnPosition}");
    }

    public override void OnNetworkDespawn()
    {
        if (NetworkManager.Singleton != null)
        {
            NetworkManager.Singleton.OnClientConnectedCallback -= OnClientConnected;
        }
    }
}