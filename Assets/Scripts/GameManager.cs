using UnityEngine;
using UnityEngine.UI;
using TMPro; 

public enum EnemyType { A, B, C, D }

[System.Serializable]
public struct EnemyProps
{
    public EnemyType type;
    public int scoreValue;
    public Color color;
    public string shapeHint; 
}

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("Enemy Configuration")]
    public EnemyProps[] enemyConfigurations = new EnemyProps[]
    {
        new EnemyProps { type = EnemyType.A, scoreValue = 1, color = Color.red, shapeHint = "Cube" },
        new EnemyProps { type = EnemyType.B, scoreValue = 3, color = Color.blue, shapeHint = "Sphere" },
        new EnemyProps { type = EnemyType.C, scoreValue = 5, color = Color.green, shapeHint = "Cylinder" },
        new EnemyProps { type = EnemyType.D, scoreValue = 10, color = Color.yellow, shapeHint = "Capsule" }
    };

    [Header("UI Elements")]
    public TextMeshProUGUI scoreText; 
    private int currentScore = 0;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }

        UpdateScoreUI();
    }

    public void AddScore(int points)
    {
        currentScore += points;
        UpdateScoreUI();
    }

    private void UpdateScoreUI()
    {
        if (scoreText != null)
        {
            scoreText.text = "Score: " + currentScore.ToString();
        }
        else
        {
            Debug.LogWarning("Score Text UI is not assigned in GameManager.");
        }
    }
}