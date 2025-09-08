using UnityEngine;

public class PlaneController : MonoBehaviour
{
    private Transform[][] spawnPoints;
    void Start()
    {
        spawnPoints = new Transform[10][];
        for (int i = 0; i < 10; i++)
        {
            spawnPoints[i] = new Transform[3];
            for (int j = 0; j < 3; j++)
            {
                spawnPoints[i][j] = Instantiate(new GameObject(),transform).transform;
                spawnPoints[i][j].localPosition = new Vector3(-3+j*3,0,-5+i);
            }
        }
    }
}
