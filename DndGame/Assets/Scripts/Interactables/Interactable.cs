using UnityEngine;

public class Interactable : MonoBehaviour
{
    [SerializeField] protected GameObject[] selectedVisuals;
    [SerializeField] protected int armorClass;

    public virtual void Start()
    {
        Hide();
    }
    public virtual void Interact()
    {
        Debug.Log("Interacted");
        Show();
    }

    public virtual void Hit(int damage)
    {
        
    }

    public virtual void EndInteract()
    {
        Hide();
    }

    public virtual int GetAC()
    {
        return armorClass;
    }

    private void Show()
    {
        foreach(GameObject visual in selectedVisuals)
            visual.SetActive(true);
    }

    private void Hide()
    {
        foreach(GameObject visual in selectedVisuals)
            visual.SetActive(false);
    }
}
