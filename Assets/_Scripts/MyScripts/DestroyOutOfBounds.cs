using UnityEngine;

public class DestroyOutOfBounds : MonoBehaviour
{
    public float BoundDistance = -10f;

    // Essentially if the asset this script is attached to leaves
    //the game area which is simply at 0 along the y-axis past its bound
    //distance- it's destroyed.
    void Update()
    {
        if (transform.position.y < BoundDistance)
        {
            Destroy(gameObject);
        }
    }
}
