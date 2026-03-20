using Unity.Netcode;
using UnityEngine;

public class RelayErrorHandler : MonoBehaviour
{
    void OnEnable()
    {
        NetworkManager.Singleton.OnTransportFailure += OnTransportFailed;
    }

    void OnDisable()
    {
        if (NetworkManager.Singleton != null)
            NetworkManager.Singleton.OnTransportFailure -= OnTransportFailed;
    }

    private void OnTransportFailed()
    {
        Debug.LogError("Relay транспорт упал! Нужно пересоздать allocation и перезапустить NetworkManager.");
        
    }
}