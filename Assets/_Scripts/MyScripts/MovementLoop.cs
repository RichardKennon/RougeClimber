using UnityEngine;
/// <summary>
/// Unfinished...
/// </summary>
public class MovementLoop : MonoBehaviour
{
    [Header("References")]
    public SaveSystem saveSystem;

    [Header("Position Settings")]
    public Vector3 StartPosition;
    public Vector3 EndPosition;
    [HideInInspector]
    public Vector3 SavePosition;

    [Header("Movement Settings")]
    public float MovementSpeed = 1f;
    public bool StartWhenTriggered = false;

    [Header("Development Settings")]
    public bool DrawGizmos = false;

    

    public void OnDrawGizmos()
    {
        if (DrawGizmos)
        {
            Gizmos.color = Color.blue;
            Gizmos.DrawSphere(StartPosition, 0.1f);
            Gizmos.DrawSphere(EndPosition, 0.1f);
            Gizmos.color = Color.lightBlue;
            Gizmos.DrawLine(StartPosition, EndPosition);
        }
    }
    void Start()
    {    
        //transform.position = StartPosition;
        transform.position = Vector3.Lerp(StartPosition, EndPosition, Mathf.PingPong(Time.time * MovementSpeed, 1));
    }

    public void TriggeredMovement()
    {
        if (StartWhenTriggered)
        {
            transform.position = Vector3.Lerp(StartPosition, EndPosition, Mathf.PingPong(Time.time * MovementSpeed, 1));
        }
    }
}
