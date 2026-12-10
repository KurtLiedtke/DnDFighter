using System.Collections.Generic;
using JetBrains.Annotations;

using UnityEngine;
using UnityEngine.UI;

public class PlayerInteractions : MonoBehaviour
{
    [Header("Buttons")]
    [SerializeField] protected Button attackButton;
    [SerializeField] protected Button attackRangeButton;
    [SerializeField] protected Button dashButton;
    [SerializeField] protected Button dodgeButton;

    [Header("Attributes")]
    [SerializeField] protected int attackMod;
    protected InputMap inputMap;
    protected Interactable currentInteractable;
    protected bool isActive;

    protected int amountActions = 1;

    public virtual void Start()
    {
        inputMap = InputMap.Instance;
        inputMap.MouseClickEvent += Interact;
        attackButton.onClick.AddListener(Attack);
    }

    public virtual void Interact()
    {
        if(!isActive) return;
        // Debug.Log("Interacted with something");
        //Debug.Log(inputMap.GetMousePosition());
        Collider2D[] results = new Collider2D[10];//List<Collider2D> results = new List<Collider2D>();
        int hits = Physics2D.OverlapCircle(inputMap.GetMousePosition(),.05f, ContactFilter2D.noFilter,results);

        if(hits <= 0)
        {
            //if(currentInteractable != null) currentInteractable.EndInteract();
            return;
        }
        // Debug.Log("HitSomething");

        if(results[0].TryGetComponent(out Interactable component))
        {
            if(currentInteractable != null) currentInteractable.EndInteract();
            currentInteractable = component;
            currentInteractable.Interact();
            // Debug.Log("Got enemy");
        }
    }

    public virtual void Attack()
    {
        
        if(!isActive) return;
        Debug.Log("PlayerInteractions");
        if(amountActions <= 0)
        {
            //Debug.Log("Action Used");
            return;
        }
        UseAction();
        //Debug.Log("Attacked");
        
        if(currentInteractable == null)
        {
            Debug.Log("null interactable");
            return;
        }
        //roll to hit;

        RollToHit();
        

    
    }

    public virtual void RangedAttack()
    {
        if(!isActive) return;
        Debug.Log("Ranged Attacked");
        
        if(currentInteractable == null)
        {
            Debug.Log("null interactable");
            return;
        }
    
    }

    public bool RollToHit()
    {
        int d20 = Random.Range(1,21);
        Debug.Log("Rolled " + d20 + " " + attackMod + " " +currentInteractable.GetAC());
        return (d20 + attackMod) >= currentInteractable.GetAC();
    }

    public void UseAction()
    {
        amountActions--;
    }

    public void ResetActions()
    {
        amountActions = 1;
    }
    public virtual void SetActive(bool active)
    {
        isActive = active;
        ResetActions();
        if(currentInteractable != null)
        {
            currentInteractable.EndInteract();
            currentInteractable = null;
        } 
    }


}
