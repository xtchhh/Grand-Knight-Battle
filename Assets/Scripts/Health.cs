using UnityEngine;

public class Health : MonoBehaviour
{
    [Header("Entity Health")]
    public float health;
    public bool hasHealth { get; private set; }

    void Update()
    {   
        HandleInstance();
    }

    public void TakeDamage(float damage)
    {
        health -= damage;
    }

    public void TakeDamage(int damage)
    {
        health -= damage;
    }

    public void Heal(float amount)
    {
        health += amount;
    }

    public void Heal(int amount)
    {
        health += amount;
    }

    void HandleInstance()
    {
        if (health < 0f)
        {
            hasHealth = false;
        }
        else
        {
            hasHealth = true;
        }
    }
}
