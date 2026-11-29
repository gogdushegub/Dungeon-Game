using UnityEngine;
using UnityEngine.UIElements;

public class GameUI : MonoBehaviour
{
    private VisualElement healthBarMask;
    private Label itemsLabel, scoreLabel;
    private int picked, score;

    void Awake()
    {
        VisualElement root = GetComponent<UIDocument>().rootVisualElement;
        healthBarMask = root.Q<VisualElement>("health-bar-mask");
        itemsLabel = root.Q<Label>("items-label");
        scoreLabel = root.Q<Label>("score-label");
    }

    void OnEnable()
    {
        CollectableItem.OnValuableCollected += OnItemCollected;
        CollectableItem.OnValuablesChanged += RefreshScore;
        EnemyAI.OnEnemyKilled += AddScore;
    }

    void OnDisable()
    {
        CollectableItem.OnValuableCollected -= OnItemCollected;
        CollectableItem.OnValuablesChanged -= RefreshScore;
        EnemyAI.OnEnemyKilled -= AddScore;
    }

    void Start() => RefreshScore();

    public void UpdateHealthBar(int health, int maxHealth) =>
        healthBarMask.style.width = Length.Percent(100f * health / maxHealth);

    void OnItemCollected(int points) { picked++; AddScore(points); }

    void AddScore(int points) { score += points; RefreshScore(); }

    void RefreshScore()
    {
        itemsLabel.text = $"SAMPLES: {picked} / {picked + CollectableItem.ValuablesLeft}";
        scoreLabel.text = $"SCORE: {score}";
    }
}