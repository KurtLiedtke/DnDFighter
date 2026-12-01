using System;
using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    [SerializeField] int playerHealth = 8;

    [SerializeField] bool isDead = false;
    public event EventHandler OnDeath;
    public void Hit(int damage)
    {
        playerHealth -= damage;
        if(playerHealth <= 0)
        {
            isDead = true;
            OnDeath?.Invoke(this, EventArgs.Empty);
        }
    }

    public bool IsPlayerDead()
    {
        return isDead;
    }
}
