using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Unity.Services.Authentication;
using Unity.Services.Core;
using Unity.Services.Lobbies;
using Unity.Services.Lobbies.Models;
using Unity.Services.Relay;
using Unity.Services.Relay.Models;
using Unity.Netcode;
using Unity.Netcode.Transports.UTP;
using UnityEngine;
using UnityEngine.SceneManagement;

public class QuickHostMenu : MonoBehaviour
{
    [Header("Настройки лобби")]
    [SerializeField] private string lobbyName = "Mark's Horror";
    [SerializeField] private int maxPlayers = 4;

    [Header("UI (опционально)")]
    [SerializeField] private GameObject localLoadingOverlay;           // панель/оверлей загрузки в меню
    [SerializeField] private UnityEngine.UI.Text statusText;           // или TMPro.TextMeshProUGUI

    private string createdLobbyId;
    private string joinCode;

    private async void Start()
    {
        SetStatus("Инициализация Unity Services...");

        try
        {
            await UnityServices.InitializeAsync();
            Debug.Log("[Start] Unity Services инициализированы");
            SetStatus("Unity Services OK");

            SetStatus("Анонимный вход...");
            await AuthenticationService.Instance.SignInAnonymouslyAsync();
            Debug.Log("[Start] Анонимный вход выполнен");
            SetStatus("Анонимный вход OK");
        }
        catch (Exception ex)
        {
            Debug.LogError($"Ошибка инициализации Unity Services: {ex.Message}");
            SetStatus("Ошибка инициализации");
        }
    }

    // Этот метод должен появиться в списке OnClick у кнопки
    public void OnPlayClicked()
    {
        _ = StartHostAsync();   // запускаем асинхронную логику без блокировки
    }

    private async Task StartHostAsync()
    {
        if (localLoadingOverlay != null)
        {
            localLoadingOverlay.SetActive(true);
        }

        SetStatus("Запуск как хост...");

        try
        {
            Debug.Log("[OnPlay] Создаём лобби");
            var createOptions = new CreateLobbyOptions { IsPrivate = false };

            Lobby lobby = await LobbyService.Instance.CreateLobbyAsync(lobbyName, maxPlayers, createOptions);
            createdLobbyId = lobby.Id;
            Debug.Log($"[OnPlay] Лобби создано: {lobby.Name} (ID: {lobby.Id})");
            SetStatus($"Лобби: {lobby.Name}");

            Debug.Log("[OnPlay] Создаём Relay allocation");
            Allocation allocation = await RelayService.Instance.CreateAllocationAsync(maxPlayers);

            Debug.Log("[OnPlay] Получаем Join Code");
            joinCode = await RelayService.Instance.GetJoinCodeAsync(allocation.AllocationId);
            Debug.Log($"[OnPlay] Join Code: {joinCode}");

            Debug.Log("[OnPlay] Обновляем лобби данными Relay");
            var data = new Dictionary<string, DataObject>
            {
                { "JoinCode", new DataObject(DataObject.VisibilityOptions.Public, joinCode) }
            };
            await LobbyService.Instance.UpdateLobbyAsync(lobby.Id, new UpdateLobbyOptions { Data = data });

            Debug.Log("[OnPlay] Настраиваем UnityTransport");

            if (NetworkManager.Singleton == null)
                throw new Exception("NetworkManager не найден в сцене");

            var transport = NetworkManager.Singleton.GetComponent<UnityTransport>();
            if (transport == null)
                throw new Exception("UnityTransport не найден на NetworkManager");

            transport.SetRelayServerData(
                ipv4Address: allocation.RelayServer.IpV4,
                port: (ushort)allocation.RelayServer.Port,
                allocationIdBytes: allocation.AllocationIdBytes,
                keyBytes: allocation.Key,
                connectionDataBytes: allocation.ConnectionData,
                hostConnectionDataBytes: null,
                isSecure: false
            );




            Debug.Log("[OnPlay] Запускаем хост");
            bool started = NetworkManager.Singleton.StartHost();

            if (!started)
                throw new Exception("Не удалось запустить хост");

            Debug.Log("[OnPlay] Хост запущен успешно");

            await Task.Delay(1500);

            string loadingSceneName = "Loading";
            Debug.Log($"Переходим в сцену: {loadingSceneName}");
            SceneManager.LoadScene(loadingSceneName);
        }
        catch (Exception ex)
        {
            Debug.LogError($"Ошибка при запуске хоста:\n{ex.Message}\n{ex.StackTrace}");
            SetStatus("Ошибка запуска");

            if (localLoadingOverlay != null)
                localLoadingOverlay.SetActive(false);
        }
    }

    private void SetStatus(string message)
    {
        Debug.Log($"[UI] {message}");

        if (statusText != null)
        {
            statusText.text = message;
        }
    }

    private void OnDestroy()
    {
        // if (!string.IsNullOrEmpty(createdLobbyId))
        //     _ = LobbyService.Instance.DeleteLobbyAsync(createdLobbyId);
    }
}