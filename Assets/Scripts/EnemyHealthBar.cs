using UnityEngine;

// Health bar above an enemy: always faces the camera and shrinks as health drops.
public class EnemyHealthBar : MonoBehaviour
{
    [SerializeField] private EnemyAI enemy;
    [SerializeField] private Transform fill; // the red bar (sprite pivot set to Left)

    void LateUpdate()
    {
        transform.forward = Camera.main.transform.forward;              // face the camera
        fill.localScale = new Vector3(enemy.HealthPercent, 1f, 1f);     // 1 = full, 0 = empty
    }
}