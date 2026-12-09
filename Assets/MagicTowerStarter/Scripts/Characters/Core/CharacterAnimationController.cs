using UnityEngine;
using UnityEngine.U2D.Animation;

[RequireComponent(typeof(Animator))]
[RequireComponent(typeof(SpriteResolver))]
public class MotaCharacterAnimationController : MonoBehaviour
{
    private static readonly int _isUpdatingHash = Animator.StringToHash("IsUpdating");
    private static readonly int _inputXHash = Animator.StringToHash("InputX");
    private static readonly int _inputYHash = Animator.StringToHash("InputY");
    private static readonly int _speedHash = Animator.StringToHash("UpdateSpeed");

    [SerializeField] private bool update = false;
    [SerializeField] private FaceDirectionType initialFaceDirection = FaceDirectionType.Down;
    [SerializeField, Min(0.1f)] private float initialAnimationSpeed = 1;

    private Animator _animator;
    private Vector2 _input;
    private bool _isUpdating;
    private float _speed;

    public Vector2 Input { set => _input = value; }
    public bool IsUpdating { set => _isUpdating = value; }
    public float Speed { set => _speed = value; }

    private void Awake() 
    {
        _animator = GetComponent<Animator>();
        
        _isUpdating = update;
        _input = FaceDirection.GetFaceDirectionByType(initialFaceDirection);
        _speed = initialAnimationSpeed;
    }

    private void Update() 
    {
        _animator.SetBool(_isUpdatingHash, _isUpdating);
        
        if (_isUpdating)
        {
            _animator.SetFloat(_speedHash, _speed);
            _animator.SetFloat(_inputXHash, _input.x);
            _animator.SetFloat(_inputYHash, _input.y);
        }
    }
}
