using UnityEngine;
using UnityEngine.UI; // Required to access the Slider component

public class HealthBar : MonoBehaviour
{
   [SerializeField] private Image image;

    public void SetMaxHealth()
    {
        
        image.fillAmount = 1;
    }

    public void SetHealth(float health)
    {
        image.fillAmount = health;
    }
}
