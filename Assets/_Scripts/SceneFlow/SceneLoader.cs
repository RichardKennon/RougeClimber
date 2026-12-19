using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class SceneLoader : MonoBehaviour
{
    [Header("Input Settings")]
    public InputActionReference nextLevel;

    public InputActionReference restart;

    void Update()
    {
        if (nextLevel.action.triggered)
        {
            LoadNextScene();
        }
        if (restart.action.triggered)
        {
            ReloadCurrentScene();
        }
    }

    public void LoadSceneByIndex(int index)
    {
        SceneManager.LoadScene(index);
    }

    public void ReloadCurrentScene()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    // Loads next scene by declaring an index counter equal to
    //  the current scene's index value + 1.
    public void LoadNextScene()
    {
        int nextIndex = SceneManager.GetActiveScene().buildIndex + 1;
        if (nextIndex < SceneManager.sceneCountInBuildSettings)
        {
            SceneManager.LoadScene(nextIndex);
        }
        else
        {
            Debug.Log("No more scenes to load.");
        }
    }
}
