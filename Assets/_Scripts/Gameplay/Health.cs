using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Health : MonoBehaviour
{

    public System.Action<int> OnHealthChanged;

    [Header("Health Bar")]
    public Slider healthSlider;
    public Image healthFill;

    [Header("Health Text")]
    public TMP_Text healthText;

    [Header("Health Settings")]
    public int maxHealth = 100;
    public int currentHealth;
    public int CurrentHealth => currentHealth;

    [Header("Damage")]
    [SerializeField] private PlayerDamageEffects damageEffects;
    [SerializeField] private PlayerMeshFlash playerMeshFlash;

    void Start()
    {
        currentHealth = maxHealth;
        healthSlider.maxValue = maxHealth;
        healthSlider.value = currentHealth;

        healthFill.color = Color.green;

        UpdateHealthUI();
    }

    public void SetHealth(int value)
    {
        currentHealth = Mathf.Clamp(value, 0,maxHealth);

        OnHealthChanged.Invoke(currentHealth);
        OnHealthChanged.Invoke(maxHealth);
    }

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);

        OnHealthChanged?.Invoke(currentHealth);

        if (damageEffects != null)
        {
            damageEffects.ShowDamageFlash();
        }
        else
        {
            Debug.LogWarning("Player's damage effects not assigned in the inspector.");
        }

        if (playerMeshFlash != null)
        {
            playerMeshFlash.Flash();
        }

        UpdateHealthUI();

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    public void Heal(int healAmount)
    {
        currentHealth += healAmount;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);
        
        OnHealthChanged?.Invoke(currentHealth);

        UpdateHealthUI();
    }

    private void UpdateHealthUI()
    {
        healthSlider.value = currentHealth;

        healthText.text = "HP " + currentHealth + " / " + maxHealth;
        if (currentHealth < 30)
        {
            healthText.color = Color.red;
        }
        else
        {
            healthText.color = Color.white;
        }
        healthFill.color = Color.Lerp(Color.red, Color.green, currentHealth / (float)maxHealth);
    }

    void Die()
    {
        Debug.Log(gameObject.name + " has died.");
        GameManager.Instance.GameOver();
        //Destroy(gameObject);
    }
}