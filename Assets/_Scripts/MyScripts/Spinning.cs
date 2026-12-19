using UnityEngine;

public class Spinning : MonoBehaviour
{
    public Vector3 rotations = new Vector3(0f, 0f, 0f);

    void Update()
    {
        transform.Rotate(rotations);
    }
}
