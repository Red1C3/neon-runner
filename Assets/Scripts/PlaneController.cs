using UnityEngine;

public class PlaneController : MonoBehaviour
{
    [SerializeField] private GameObject barrierPrefab,barPrefab;
    [SerializeField] private int columnsCount=10;
    public const string OBSTACLES_TAG = "Obstacles";
    private Transform[][] _spawnPoints;
    void Start()
    {
        _spawnPoints = new Transform[columnsCount][];
        var zStep = 0.0f;
        for (int i = 0; i < columnsCount; i++)
        {
            _spawnPoints[i] = new Transform[3];
            for (int j = 0; j < 3; j++)
            {
                var xOffset = 0.0f;
                if (j == 0)
                {
                    xOffset = -0.2f;
                }

                if (j == 2)
                {
                    xOffset = 0.2f;
                }

                var spawnPointObj = new GameObject();
                spawnPointObj.transform.parent = transform;
                _spawnPoints[i][j] = spawnPointObj.transform;
                _spawnPoints[i][j].localPosition = new Vector3(-3+j*3 + xOffset,0,-5+zStep);
                _spawnPoints[i][j].localScale = new Vector3(1,1,0.1f);
            }

            zStep += 10.0f / ((float)columnsCount);
        }
    }

    public void RebuildPlane()
    {
        var obstecales=GameObject.FindGameObjectsWithTag(OBSTACLES_TAG);
        foreach (var obstecale in obstecales)
        {
            if (obstecale.transform.parent.parent == transform)
            {
                Destroy(obstecale.gameObject);
            }
        }

        foreach (var spawnPointsColumn in _spawnPoints)
        {
            foreach (var spawnPoint in spawnPointsColumn)
            {
                var rand = Random.Range(0.0f, 1.0f);
                if (rand < 0.5f)
                {
                    if (rand < 0.25f)
                    {
                        Instantiate(barrierPrefab, spawnPoint.position+Vector3.up*0.5f, spawnPoint.rotation,spawnPoint);
                    }
                    else
                    {
                        Instantiate(barPrefab, spawnPoint.position+Vector3.up*1.5f, spawnPoint.rotation,spawnPoint);
                    }
                }
            }
        }
    }
}
