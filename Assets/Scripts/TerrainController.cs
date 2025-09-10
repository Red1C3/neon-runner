using UnityEngine;

public class TerrainController : MonoBehaviour
{
    public const string CoinTag= "Coin";
    [SerializeField] private float initialSpeed=1;
    [SerializeField] private Transform breakingPoint;
    [SerializeField] private float speedMultiplier=1;
    private PlaneController[] _planes;
    public float speed;
    public float DistanceTraveled { get; private set; }
    void Start()
    {
        speed = initialSpeed;
        _planes = GetComponentsInChildren<PlaneController>();
    }

    public void Update()
    {
        for(int i=0;i<_planes.Length;i++)
        {
            var plane= _planes[i];
            if (plane.transform.position.z <= breakingPoint.position.z)
            {
                plane.transform.localPosition=new Vector3(plane.transform.localPosition.x,plane.transform.localPosition.y,
                    plane.transform.localPosition.z+plane.transform.localScale.z*20);
                plane.RebuildPlane();
            }
        }
        speed+=Time.deltaTime*speedMultiplier;
        GetComponentInParent<GameController>().AddScore(Time.deltaTime*speed,false);
    }
    public void FixedUpdate()
    {
        DistanceTraveled += speed * Time.fixedDeltaTime;
        
        transform.position=new Vector3(transform.position.x,transform.position.y,
            transform.position.z-(speed*Time.fixedDeltaTime));
    }

    public float GetInitialSpeed()
    {
        return initialSpeed;
    }
}
