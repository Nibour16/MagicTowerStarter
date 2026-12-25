using UnityEngine;
using UnityEngine.U2D.Animation;

[RequireComponent(typeof(Animator))]
[RequireComponent(typeof(SpriteResolver))]
public class EntityAnimationController : MonoBehaviour
{
    private static readonly int _isUpdatingHash = Animator.StringToHash("IsUpdating");
    private static readonly int _inputXHash = Animator.StringToHash("InputX");
    private static readonly int _inputYHash = Animator.StringToHash("InputY");
    private static readonly int _speedHash = Animator.StringToHash("UpdateSpeed");

    [SerializeField] private bool update = false;
    [SerializeField, Min(0.1f)] private float initialAnimationSpeed = 1;

    private Animator _animator;
    private SpriteResolver _resolver;
    private MotaDirection _initialFaceDirection;
    private bool _initializedFaceDirection = false;
    private Vector2 _input;
    private bool _isUpdating;
    private float _speed;

    public MotaDirection InitialFaceDirection 
    {
        get 
        {
            if (_initializedFaceDirection) return _initialFaceDirection;

            int category = int.Parse(_resolver.GetCategory());
            _initializedFaceDirection = true;

            return _initialFaceDirection = category switch
            {
                1 => MotaDirection.Left,
                2 => MotaDirection.Right,
                3 => MotaDirection.Up,
                _ => MotaDirection.Down,
            };
        }
    }

    public Vector2 Input { set => _input = value; }
    public bool IsUpdating { get => _isUpdating;  set => _isUpdating = value; }
    public float Speed { set => _speed = value; }
    
    private void Awake() 
    {
        _animator = GetComponent<Animator>();
        _resolver = GetComponent<SpriteResolver>();

        _isUpdating = update;
        _input = InitialFaceDirection.EnumToVector2();
        _speed = initialAnimationSpeed;
    }

    private void Update() 
    {
        if (gameObject.IsDestroying()) return;
        
        _animator.SetBool(_isUpdatingHash, _isUpdating);
        _animator.SetFloat(_speedHash, _speed);
        _animator.SetFloat(_inputXHash, _input.x);
        _animator.SetFloat(_inputYHash, _input.y);
    }

    public AnimatorStateInfo GetStateInfo(int layer) => _animator.GetCurrentAnimatorStateInfo(layer);

    public void Play(int stateNameHash, int layer, float normalizedTime) 
    {
        _animator.Play(stateNameHash, layer, normalizedTime);
    }

    public void Play(int stateNameHash, int layer) 
    {
        _animator.Play(stateNameHash, layer);
    }

    public void Play(int stateNameHash)
    {
        _animator.Play(stateNameHash);
    }

    private void OnDestroy()
    {
        _animator.SetFloat(_speedHash, 0);
    }
}