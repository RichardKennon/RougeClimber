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
        if (save.action.triggered)
        {
            Save();
        }
        else if (load.action.triggered)
        {
            Load();
        }
    }

    public void Save()
    {
        saveSystem.SaveGame();
    }

    public void Load()
    {
        saveSystem.LoadGame();
    }
}
