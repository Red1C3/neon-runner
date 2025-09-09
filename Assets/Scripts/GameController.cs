using System;
using TMPro;
using UnityEngine;

public class GameController : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI coinsText,scoreText;
    [SerializeField] private TerrainController terrainController;
    [SerializeField] private Player player;

    public void LateUpdate()
    {
        coinsText.text=player.Coins.ToString();
        scoreText.text = Mathf.RoundToInt(terrainController.DistanceTraveled).ToString();
    }

    public void GameOver()
    {
        terrainController.speed=0;
    }
}
