using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Put this on a GameObject in your first scene (Persistent, build index 0).
/// When the game starts, it loads the Space scene (build index 1) on top of it
/// if Space is not already loaded.
/// </summary>
public class Startup : MonoBehaviour
{
    // Must match Build Settings: Space is the second scene (index 1) after Persistent (0).
    const int SpaceSceneIndex = 1;

    void Start()
    {
        if (IsSceneLoaded(SpaceSceneIndex))
            return;

        SceneManager.LoadScene(SpaceSceneIndex, LoadSceneMode.Additive);
    }

    static bool IsSceneLoaded(int buildIndex)
    {
        for (int i = 0; i < SceneManager.sceneCount; i++)
        {
            Scene scene = SceneManager.GetSceneAt(i);
            if (scene.buildIndex == buildIndex)
                return true;
        }

        return false;
    }
}
