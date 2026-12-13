using System.Xml.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ScoreManager : MonoBehaviour
{
    public TextMeshProUGUI scoreText;

    public int startingScore = 200;
    public int score;
    public int peakScore;

    [SerializeField] private GameStateSystem gameStateSystem;
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    private void Start()
    {
        score = startingScore;
        peakScore = startingScore;
        UpdateScore();
    }
    private void UpdateScore()
    {
       scoreText.text = "Score: " + score;
    }
        
    public void AddScore(int amount)
    {
        score += amount;
        if (score > peakScore) peakScore = score;
        HighScore.Submit(score); 
        UpdateScore();
    }
    public void RefundScore(int amount)
    {
        score += amount;
        UpdateScore();
    }
    public void RemoveScore(int amount)
    {
        score -= amount;
        if (score < 0)
            gameStateSystem.SwitchState(GameStateSystem.GameState.GameOver);

        UpdateScore();
    }

}
