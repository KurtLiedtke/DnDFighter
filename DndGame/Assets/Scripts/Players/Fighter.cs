using UnityEngine;

public class Fighter : PlayerInteractions
{
    public override void Start()
    {
        base.Start();
        
    }

    public override void Interact()
    {
        base.Interact();
    }

    public override void SetActive(bool active)
    {
        base.SetActive(active);
    }

    public override void Attack()
    {
        
        if(!isActive) return;
        Debug.Log("Figher");
        if(amountActions <= 0)
        {
            Debug.Log("Action Used");
            return;
        }
        UseAction();
        
        if(currentInteractable == null)
        {
            Debug.Log("null interactable");
            return;
        }
        if(!RollToHit()) return;
        int damage = Random.Range(1,9);
        Debug.Log("Hit for " + damage);
        currentInteractable.Hit(damage);
        
    }
}
