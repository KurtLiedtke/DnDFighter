using System;
using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    [SerializeField] int playerHealth = 8;
    [SerializeField] int playerHealthMax = 8;

    [SerializeField] bool isDead = false;

    [SerializeField] HealthBar healthBar;
    public event EventHandler OnDeath;
 
    
    public void Hit(int damage)
    {
        playerHealth -= damage;
        if(playerHealth <= 0)
        {
            playerHealth = 0;
            isDead = true;
            OnDeath?.Invoke(this, EventArgs.Empty);
        }
        
        healthBar.SetHealth(playerHealth/(float)playerHealthMax);
    }

    public bool IsPlayerDead()
    {
        return isDead;
    }
}
