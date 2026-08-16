using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Plays the authored LoadingScene for a minimum duration while preloading the
/// destination scene in the background.
/// </summary>
public sealed class LoadingSceneController : MonoBehaviour
{
    [SerializeField] private string sceneToLoad = "MainScene";
    [SerializeField, Min(0f)] private float minimumDisplaySeconds = 4f;

    private bool _isLoading;

    private void Start()
    {
        if (!_isLoading)
            StartCoroutine(LoadRoutine());
    }

    private IEnumerator LoadRoutine()
    {
        _isLoading = true;

        if (string.IsNullOrWhiteSpace(sceneToLoad))
        {
            Debug.LogWarning("[LoadingSceneController] No destination scene is configured.");
            yield break;
        }

        AsyncOperation operation = SceneManager.LoadSceneAsync(sceneToLoad);
        if (operation == null)
        {
            Debug.LogWarning($"[LoadingSceneController] Could not begin loading '{sceneToLoad}'.");
            yield break;
        }

        operation.allowSceneActivation = false;
        float shownAt = Time.realtimeSinceStartup;

        while (operation.progress < 0.9f || Time.realtimeSinceStartup - shownAt < minimumDisplaySeconds)
            yield return null;

        operation.allowSceneActivation = true;
    }
}
