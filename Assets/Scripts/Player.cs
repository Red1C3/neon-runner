using UnityEngine;

public class Player : MonoBehaviour
{
    [SerializeField] private Transform middleLane,leftLane,rightLane,playerBody;
    [SerializeField] private float hSpeed=1,vSpeed=1;
    [SerializeField] private AudioSource runningAudioSource,jumpAudioSource,gulpAudioSource;
    private float _hFac,_vFac;
    private Transform _currentLane,_lanes;
    private const float LerpThreshold = 0.1f;
    private Animator _animator;
    private const string JumpBoolName = "Jump";
    private const string RollBoolName = "Roll";
    private const float JumpHeight = 3.0f;
    private GameController _gameController;
    public int Coins { private set; get; }
    public void Start()
    {
        Coins = 0;
        _hFac = 1;
        _vFac = 1;
        _currentLane = middleLane;
        _lanes = _currentLane.parent;
        _animator=GetComponentInChildren<Animator>();
        _gameController=GetComponentInParent<GameController>();
    }

    public void Update()
    {
        if (Input.GetKeyDown(KeyCode.RightArrow) && _hFac>LerpThreshold)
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
        }else if (Input.GetKeyDown(KeyCode.LeftArrow) && _hFac>LerpThreshold)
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

        if (Input.GetKeyDown(KeyCode.UpArrow) && transform.position.y<1.5f)
        {
            _vFac = 0;
            _lanes.position = Vector3.up * JumpHeight;
            _animator.SetBool(JumpBoolName,true);
            _animator.SetBool(RollBoolName,false);
            runningAudioSource.Pause();
            if(Time.timeScale.Equals(1.0f))
                jumpAudioSource.Play();
        }

        if (_vFac>1-LerpThreshold && _lanes.position.y.Equals(3))
        {
            _vFac = 0;
            _lanes.position = Vector3.up;
            _animator.SetBool(JumpBoolName,false);
            runningAudioSource.Play();
        }

        if (Input.GetKeyDown(KeyCode.DownArrow) && transform.position.y>0.5f)
        {
            _vFac = 0;
            _lanes.position =Vector3.zero;
            _animator.SetBool(RollBoolName,true);
            _animator.SetBool(JumpBoolName,false);
            runningAudioSource.Pause();
        }

        if (_vFac > 1 - LerpThreshold && _lanes.position.y.Equals(0))
        {
            _vFac = 0;
            _lanes.position = Vector3.up;
            _animator.SetBool(RollBoolName,false);
            runningAudioSource.Play();
        }
    }

    public void FixedUpdate()
    {
        _hFac = Mathf.Clamp(_hFac+Time.fixedDeltaTime*hSpeed,0,1);
        _vFac = Mathf.Clamp(_vFac+Time.fixedDeltaTime*vSpeed,0,1);
        transform.position = new Vector3(
            Mathf.Lerp(transform.position.x,_currentLane.position.x,_hFac),
            Mathf.Lerp(transform.position.y,_currentLane.position.y,_vFac)
        );
        playerBody.position = new Vector3(
            transform.position.x,
            Mathf.Max(0,transform.position.y - 1)
        );
    }
    public void OnTriggerEnter(Collider other)
    {
        if (other.transform.tag.Equals(TerrainController.CoinTag))
        {
            Coins++;
            Destroy(other.gameObject);
            _gameController.AddScore(1,true);
            gulpAudioSource.Play();
        } else if (other.transform.parent.tag.Equals(PlaneController.ObstaclesTag))
        {
            _gameController.GameOver();
        }
    }

    public void SetAnimationPlaybackSpeed(float speed)
    {
        _animator.speed = speed;
        runningAudioSource.pitch = Mathf.Min(1.5f,speed);
    }
}
