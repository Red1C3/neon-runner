using UnityEngine;

public class GameController : MonoBehaviour
{
    public void GameOver()
    {
        GetComponentInChildren<TerrainController>().speed=0;
    }
}
