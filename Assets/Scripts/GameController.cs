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

    public void LateUpdate()
    {
        coinsText.text=player.Coins.ToString();
        scoreText.text = Mathf.RoundToInt(terrainController.DistanceTraveled).ToString();
    }

    public void GameOver()
    {
        Time.timeScale = 0.0f;
        gameOverPanel.SetActive(true);
        gameOverCoinsText.text="Coins "+player.Coins;
        gameOverScoreText.text= "Score "+Mathf.RoundToInt(terrainController.DistanceTraveled);
    }

    public void ReloadScene()
    {
        SceneManager.LoadScene("Scenes/ArcadeGameplay");
        Time.timeScale = 1.0f;
    }
}
