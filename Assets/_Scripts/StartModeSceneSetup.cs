using UnityEditor;
using UnityEditor.SceneManagement;
/*
[InitializeOnLoad]
public static class StartupSceneLoader
{
    static StartupSceneLoader()
    {
        EditorApplication.delayCall += OpenStartupScene;
    }

    private static void OpenStartupScene()
    {
        string scenePath = "Assets/_Scenes/sandbox.unity";

        if (EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
        {
            EditorSceneManager.OpenScene(scenePath);
        }
    }
}
*/
//Alternatively: Open the Scene in Unity, then Save Project, Close Unity, 
// //the next time Unity is Open the SCen will load on Start