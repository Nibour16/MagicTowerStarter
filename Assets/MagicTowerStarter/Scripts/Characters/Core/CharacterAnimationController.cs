using UnityEngine;

[RequireComponent(typeof(Animator))]
public class MotaCharacterAnimationController : MonoBehaviour
{
    private static readonly int _isUpdatingHash = Animator.StringToHash("IsUpdating");
    private static readonly int _inputXHash = Animator.StringToHash("InputX");
    private static readonly int _inputYHash = Animator.StringToHash("InputY");

    private Animator _animator;
    private Vector2 _input;
    private bool _isUpdating;

    public Vector2 Input { set => _input = value; }
    public bool IsUpdating { set => _isUpdating = value; }

    private void Awake() 
    {
        _animator = GetComponent<Animator>();
    }

    public void UpdateAnimation() 
    {
        _animator.SetBool(_isUpdatingHash, _isUpdating);

        if (_isUpdating) 
        {
            _animator.SetFloat(_inputXHash, _input.x);
            _animator.SetFloat(_inputYHash, _input.y);
        }
    }
}
