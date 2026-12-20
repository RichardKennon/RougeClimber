using UnityEngine;

public class PlayerCameraManager : MonoBehaviour
{
    [Header("Camera Objects")]
    public GameObject thirdPersonCamera;
    //Leave empty if not menu.
    public GameObject MenuCamera;

    void Start()
    {
        if (MenuCamera == null)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
            if (thirdPersonCamera != null)
            {
                thirdPersonCamera.SetActive(true);
            }
        }
        else
        {
            Cursor.visible = true;
            Cursor.lockState = CursorLockMode.None;
        }
    }
}
