using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;

public class GameManager : MonoBehaviour
{
    [SerializeField] private Knight knight;
    public static GameManager Instance { get; private set; }
    private int score;
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }
    private void OnEnable()
    {
        knight.OnCoinPickUp += Knight_OnCoinPickUp;
    }
    private void OnDisable()
    {
        knight.OnCoinPickUp -= Knight_OnCoinPickUp;
    }
    private void Knight_OnCoinPickUp(object sender, Knight.OnCoinPickUpEventArgs e)
    {
        AddScore(e.coinValue);
    }

    private void AddScore(int coinScore)
    {
        this.score += coinScore;
        Debug.Log("coinScore: " + coinScore);
        Debug.Log("Score: " + score);
    }

    public int GetScore()
    {
        return score;
    }
}
