using System;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameController : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI coinsText,scoreText,gameOverCoinsText,gameOverScoreText;
    [SerializeField] private TerrainController terrainController;
    [SerializeField] private Player player;
    [SerializeField] private GameObject gameOverPanel;
    private float _score;
    private AudioSource[] _audioSources;

    public void Start()
    {
        _score = 0;
        _audioSources=GetComponentsInChildren<AudioSource>();
    }
    public void LateUpdate()
    {
        coinsText.text=player.Coins.ToString();
        scoreText.text = Mathf.RoundToInt(_score).ToString();
        gameOverCoinsText.text="Soda "+player.Coins;
        gameOverScoreText.text= "Score "+Mathf.RoundToInt(_score);
        player.SetAnimationPlaybackSpeed(terrainController.speed/terrainController.GetInitialSpeed());
    }

    public void GameOver()
    {
        Time.timeScale = 0.0f;
        foreach (var audioSource in _audioSources)
        {
            audioSource.Stop();
        }
        gameOverPanel.SetActive(true);
    }

    public void ReloadScene()
    {
        SceneManager.LoadScene("Scenes/ArcadeGameplay");
        Time.timeScale = 1.0f;
    }

    public void AddScore(float amount,bool sqrt)
    {
        if (sqrt)
        {
            _score += amount*Mathf.Sqrt(terrainController.DistanceTraveled);
        }
        else
        {
            _score += amount;
        }
    }
}
