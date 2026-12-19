using UnityEngine;

public class EnemyAttackVModule : MonoBehaviour
{
    public AttackConfig config;
    float lastAttackTime;
    void Update()
    {
        if (config == null)
        {
            return;
        }
        if (Time.time < lastAttackTime + config.cooldown)
        {
            return;
        }
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player == null)
        {
            return;
        }
        float distance = Vector3.Distance(transform.position, player.transform.position);
        if (distance <= config.range)
        {
            Health health = player.GetComponent<Health>();
            if (health != null)
            {
                health.currentHealth -= config.damage;
                lastAttackTime = Time.time;
            }
        }
    }
}
