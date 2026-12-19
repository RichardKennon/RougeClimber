using UnityEngine;

public class HealthMod10V : MonoBehaviour
{
    public HealthConfig config;
    public int currentHealth;
    void Start()
    {
        if (config != null)
        {
            currentHealth = config.maxHealth;
        }
        else
        {
            Debug.Log(gameObject.name + " has no HealthConfig assigned.");
        }
    }

    void Update()
    {
        if ( currentHealth <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        Destroy(gameObject);
    }
}
