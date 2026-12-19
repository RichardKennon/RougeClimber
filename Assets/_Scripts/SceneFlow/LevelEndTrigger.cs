using UnityEngine;

public class LevelEndTrigger : MonoBehaviour
{
    public SceneLoader sceneLoader;
    public int targetSceneIndex = 0;
    
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            sceneLoader.LoadSceneByIndex(targetSceneIndex);
        }
    }
}
