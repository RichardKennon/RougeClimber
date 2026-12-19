using UnityEngine;
public class Pickup : MonoBehaviour
{
    public bool OptionalWinTrigger = false;

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("A Gem has been found!");

            if (OptionalWinTrigger)
            {
                GameManager.Instance.WinGame();
            }
            
            Destroy(gameObject);
        }
    }

}