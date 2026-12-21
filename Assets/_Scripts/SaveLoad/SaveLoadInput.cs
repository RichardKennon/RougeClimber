using UnityEngine;
using UnityEngine.InputSystem;

public class SaveLoadInput : MonoBehaviour
{
    [SerializeField]
    private SaveSystem saveSystem;

    [Header("Input Settings")]
    public InputActionReference save;
    public InputActionReference load;

    void Update()
    {
        if (save != null && save.action.triggered)
        {
            Save();
        }
        else if (load != null && load.action.triggered)
        {
            Load();
        }
    }

    public void Save()
    {
        if (saveSystem != null)
        {
            saveSystem.SaveGame();
        }
    }

    public void Load()
    {
        if (saveSystem != null)
        {
            saveSystem.LoadGame();
        }
    }

    public void ContinueGame(int sceneIndex)
    {
        if (saveSystem != null)
        {
            saveSystem.ContinueGame(sceneIndex);
        }
    }

    public void NewGame(int sceneIndex)
    {
        if (saveSystem != null)
        {
            saveSystem.NewGame(sceneIndex);
        }
    }

    public void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
