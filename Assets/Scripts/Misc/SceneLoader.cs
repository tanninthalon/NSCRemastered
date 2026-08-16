using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    [SerializeField] private string sceneToLoad;
    [SerializeField, Min(0f)] private float sceneLoadDelay;

    private bool _isLoading;

    public void LoadScene()
    {
        if (_isLoading)
            return;

        if (string.IsNullOrWhiteSpace(sceneToLoad))
        {
            Debug.LogWarning("[SceneLoader] No target scene is configured.");
            return;
        }

        StartCoroutine(LoadSceneRoutine());
    }

    private IEnumerator LoadSceneRoutine()
    {
        _isLoading = true;

        if (sceneLoadDelay > 0f)
            yield return new WaitForSecondsRealtime(sceneLoadDelay);

        SceneManager.LoadScene(sceneToLoad);
    }
}
