using UnityEngine;

public class Player : MonoBehaviour
{
    [SerializeField] private Transform middleLane,leftLane,rightLane;
    [SerializeField] private float speed=1;
    private float _hFac;
    private Transform _currentLane;

    public void Start()
    {
        _hFac = 0;
        _currentLane = middleLane;
    }

    public void Update()
    {
        if (Input.GetKeyDown(KeyCode.RightArrow))
        {
            if(_currentLane == rightLane)
            {
                
            }else if (_currentLane == leftLane)
            {
                _currentLane = middleLane;
                _hFac = 0;
            }
            else
            {
                _currentLane = rightLane;
                _hFac = 0;
            }
        }else if (Input.GetKeyDown(KeyCode.LeftArrow))
        {
            if(_currentLane == rightLane)
            {
                _currentLane = middleLane;
                _hFac = 0;
            }else if (_currentLane == leftLane)
            {
                
            }
            else
            {
                _currentLane = leftLane;
                _hFac = 0;
            }
        }
    }

    public void FixedUpdate()
    {
        _hFac = Mathf.Clamp(_hFac+Time.fixedDeltaTime*speed,0,1);
        transform.position=Vector3.Lerp(transform.position,_currentLane.position,
            _hFac);
    }
}
