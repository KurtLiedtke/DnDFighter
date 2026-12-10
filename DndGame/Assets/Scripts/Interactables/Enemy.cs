using Unity.VisualScripting;
using UnityEngine;

public class Enemy : Interactable
{
    [SerializeField] int enemyHealth = 10;
    [SerializeField] int enemyHealthMax = 10;
    [SerializeField] Transform healthBar;
    public override void Hit(int damage)
    {
        enemyHealth -= damage;
        healthBar.localScale = new Vector3(enemyHealth/(float)enemyHealthMax*1.5f,healthBar.localScale.y,0); 
        if(enemyHealth <= 0)
        {
            Destroy(gameObject);
        }
    }

    
}
