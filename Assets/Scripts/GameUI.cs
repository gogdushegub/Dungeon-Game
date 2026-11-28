using UnityEngine;
using UnityEngine.UIElements;

// Controls the HUD built in UI Builder.
public class GameUI : MonoBehaviour
{
    private VisualElement healthBarMask;

    void Awake()
    {
        VisualElement root = GetComponent<UIDocument>().rootVisualElement;
        healthBarMask = root.Q<VisualElement>("health-bar-mask");
    }

    // Shrinks or grows the orange bar; the red gauge shows behind it
    public void UpdateHealthBar(int health, int maxHealth)
    {
        float percent = (float)health / maxHealth * 100f;
        healthBarMask.style.width = Length.Percent(percent);
    }
}