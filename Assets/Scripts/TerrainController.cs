using UnityEngine;

public class TerrainController : MonoBehaviour
{
    [SerializeField] private float initialSpeed=1;
    [SerializeField] private Transform breakingPoint;
    private Transform[] _planes;
    void Start()
    {
        _planes = GetComponentsInChildren<Transform>();
        
    }

    public void Update()
    {
        for(int i=1;i<_planes.Length;i++)
        {
            var plane= _planes[i];
            if (plane.position.z <= breakingPoint.position.z)
            {
                plane.localPosition=new Vector3(plane.localPosition.x,plane.localPosition.y,
                    plane.localPosition.z+plane.localScale.z*20);
            }
        }
    }
    public void FixedUpdate()
    {
        transform.position=new Vector3(transform.position.x,transform.position.y,
            transform.position.z-(initialSpeed*Time.fixedDeltaTime));
    }
}
