using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SaveSystem : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Health playerHealth;
    [SerializeField] private Transform playerTransform;
    //
    [SerializeField] private Transform platform1SavePosition;

    private string savePath;

    private void Start()
    {
        if (playerHealth != null && playerTransform != null)
        {
            LoadGame();
        }
    }

    private void Awake()
    {
        savePath = Path.Combine(
        Application.persistentDataPath,
        "save.json");
    }

    public void SaveGame()
    {
        if (playerHealth == null || playerTransform == null)
        {
            Debug.LogWarning("Cannot save: player references are not assigned.");
            return;
        }

        SaveData data = new SaveData();

        data.playerHealth = playerHealth.CurrentHealth;
        data.playerPosX = playerTransform.position.x;
        data.playerPosY = playerTransform.position.y;
        data.playerPosZ = playerTransform.position.z;
/*
        data.platform1PosX = platform1SavePosition.position.x;
        data.platform1PosY = platform1SavePosition.position.y;
        data.platform1PosZ = platform1SavePosition.position.z;
*/
        string json = JsonUtility.ToJson(data, true);
        File.WriteAllText(savePath, json);
        Debug.Log($"Game Saved:\n{savePath}");
    }

    public void LoadGame()
    {
        if (!File.Exists(savePath))
        {
            Debug.Log("No save file found.");
            return;
        }

        if (playerHealth == null || playerTransform == null)
        {
            Debug.LogWarning("Cannot load: player references are not assigned.");
            return;
        }

        string json = File.ReadAllText(savePath);

        SaveData data = JsonUtility.FromJson<SaveData>(json);

        playerHealth.SetHealth(data.playerHealth);

        Vector3 loadedPosition = new Vector3(data.playerPosX, data.playerPosY, data.playerPosZ);

        CharacterController controller = playerTransform.GetComponent<CharacterController>();

        if (controller != null)
        {
            controller.enabled = false;
        }

        playerTransform.position = loadedPosition;

        if (controller != null)
        {
            controller.enabled = true;
        }

        Debug.Log("Game Loaded");
    }

    public void DeleteSave()
    {
        if (File.Exists(savePath))
        {
            File.Delete(savePath);

            Debug.Log("Save Deleted");
        }
    }

    public bool HasSave()
    {
        return File.Exists(savePath);
    }

    public void ContinueGame(int sceneIndex)
    {
        if (!HasSave())
        {
            Debug.Log("Cannot continue: no save file found.");
            return;
        }

        SceneManager.LoadScene(sceneIndex);
    }

    public void NewGame(int sceneIndex)
    {
        DeleteSave();
        SceneManager.LoadScene(sceneIndex);
    }
}
