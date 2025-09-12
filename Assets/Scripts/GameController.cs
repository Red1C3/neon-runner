using System;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameController : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI coinsText,scoreText,
        gameOverCoinsText,gameOverScoreText,gameOverHighScoreText;
    
    [SerializeField] private TerrainController terrainController;
    [SerializeField] private Player player;
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private Transform[] gates;
    private float _score;
    private AudioSource[] _audioSources;
    private const float DistanceFactor = 1.0f / 50.0f;
    private const float GateLowerZ = -6.0f,GateUpperZ = 0.0f;
    private const string SceneName="Scenes/ArcadeGameplay";
    private bool _gameOver=false;

    public void Start()
    {
        _score = 0;
        _audioSources=GetComponentsInChildren<AudioSource>();
        Cursor.visible = false;
    }

    public void FixedUpdate()
    {
        foreach (var gate in gates)
        {
            var distanceToPlayer =  gate.position.z- player.transform.position.z;
            gate.localPosition = new Vector3(
                gate.localPosition.x,
                Mathf.Lerp(GateLowerZ,GateUpperZ,distanceToPlayer*DistanceFactor),
                gate.localPosition.z
                );
        }
    }

    public void LateUpdate()
    {
        if (_gameOver)
        {
            if (Mathf.RoundToInt(_score) > PlayerPrefs.GetInt("HighScore"))
            {
                PlayerPrefs.SetInt("HighScore", Mathf.RoundToInt(_score));
            }
        }
        coinsText.text=player.Coins.ToString();
        scoreText.text = Mathf.RoundToInt(_score).ToString();
        gameOverCoinsText.text="Soda "+player.Coins;
        gameOverScoreText.text= "Score "+Mathf.RoundToInt(_score);
        gameOverHighScoreText.text="HighScore "+PlayerPrefs.GetInt("HighScore");
        player.SetAnimationPlaybackSpeed(terrainController.speed/terrainController.GetInitialSpeed());
        if (Input.GetKey("escape"))
        {
            Application.Quit();
        }
    }

    public void GameOver()
    {
        Time.timeScale = 0.0f;
        foreach (var audioSource in _audioSources)
        {
            audioSource.Stop();
        }
        gameOverPanel.SetActive(true);
        _gameOver=true;
        Cursor.visible = true;
    }

    public void ReloadScene()
    {
        SceneManager.LoadScene(SceneName);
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
