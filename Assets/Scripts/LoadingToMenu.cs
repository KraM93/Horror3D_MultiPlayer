using System.Collections;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LoadingToMenu : MonoBehaviour
{
    [Header("Настройки")]
    [SerializeField] private string gameSceneName = "Game";           // ← точное имя игровой сцены из Build Settings
    [SerializeField] private float minShowTime = 7f;                  // ← минимум секунд показа экрана (меняй в инспекторе)

    [Header("UI (опционально)")]
    [SerializeField] private UnityEngine.UI.Slider progressBar;       // прогресс-бар
    [SerializeField] private UnityEngine.UI.Text progressText;        // текст прогресса


    private void Start()
    {
        DontDestroyOnLoad(gameObject);
        // Запускаем загрузку сцены через Netcode (если мы хост)
        if (NetworkManager.Singleton != null && NetworkManager.Singleton.IsHost)
        {
            Debug.Log($"[Loading] Хост начинает загрузку сцены: {gameSceneName}");
            NetworkManager.Singleton.SceneManager.LoadScene(gameSceneName, LoadSceneMode.Single);
        }
        else
        {
            Debug.LogWarning("[Loading] Не хост → загрузка сцены не запускается автоматически");
        }

        // Запускаем таймер, который гарантированно держит экран minShowTime секунд
        StartCoroutine(ShowLoadingForMinimumTime());
    }


    private IEnumerator ShowLoadingForMinimumTime()
    {
        float elapsed = 0f;

        while (elapsed < minShowTime)
        {
            elapsed += Time.deltaTime;

            // Фейковый прогресс (растёт плавно от 0 до 100%)
            float fakeProgress = elapsed / minShowTime;

            if (progressBar != null)
            {
                progressBar.value = fakeProgress;
            }

            if (progressText != null)
            {
                progressText.text = $"Загрузка... {(fakeProgress * 100f):F0}%";
            }

            yield return null;
        }

        // Время истекло — скрываем экран
        Debug.Log($"[Loading] Прошло {minShowTime} секунд → скрываем экран загрузки");
        gameObject.SetActive(false);  // или Destroy(gameObject); или анимация fade out

        // Если был CanvasGroup — можно сделать плавное затухание:
        // var canvasGroup = GetComponent<CanvasGroup>();
        // if (canvasGroup != null) canvasGroup.alpha = 0f;
    }


    private void OnDestroy()
    {
        // На всякий случай останавливаем корутины
        StopAllCoroutines();
    }
}