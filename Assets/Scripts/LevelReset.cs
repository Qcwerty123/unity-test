using UnityEngine;
using UnityEngine.SceneManagement;

public sealed class LevelReset : MonoBehaviour
{
    private bool reloading;

    public void ReloadScene()
    {
        if (reloading)
            return;

        var scene = SceneManager.GetActiveScene();
        if (scene.buildIndex < 0)
        {
            Debug.LogError($"Add {scene.name} to Scenes In Build.", this);
            return;
        }

        reloading = true;
        SceneManager.LoadSceneAsync(scene.buildIndex, LoadSceneMode.Single);
    }
}
