using UnityEngine;
using UnityEngine.SceneManagement;
using UnityGameStarter.CommonData;
using UnityGameStarter.Gameplay.CharacterMovement;
using UnityGameStarter.Gameplay.GridSystem;
using UnityGameStarter.Gameplay.PlayerSystem;
using UnityGameStarter.SceneManagement;
using UnityGameStarter.TimerSystem;

[RequireComponent(typeof(InputManager))]
public class Player2D_GridBased : BasePlayerMovement, IGridSnappable
{
    [Header("Grid")]
    [SerializeField] private string[] blockableLayers = { "Wall" };
    [SerializeField] private bool releaseCurrentCellOnMovingStart = false;

    [Header("Mota Features")]
    [SerializeField] private EntityAnimationController animController;

    [HideInInspector] public GameObject deadEntity = null;

    private bool _isMoving;
    private Timer _timer;
    private InputManager _inputManager;
    private SnappableGridManager _gridManager;
    private GridBasedMovement _movement;
    public GridBasedMovement Movement => _movement;

    private SnappableGridManager GridManager 
    {
        get 
        {
            if (!_gridManager)
                _gridManager = FindAnyObjectByType<SnappableGridManager>();

            return _gridManager;
        }    
    }

    protected override Transform ControlSource => transform;
    protected override bool UseControlRotation => false;

    protected override Vector2 MoveInput => _inputManager.Move;
    protected override bool PauseInput => _inputManager.Pause;

    public override Vector2 MoveDirection2D => _movement.FaceDirectionVector;

    public bool IsMoving 
    {
        get 
        {
            if (_movement == null) return false;

            float threshold = 0.001f;
            bool isMoving = Mathf.Abs(_movement.Velocity.x) > threshold 
                || Mathf.Abs(_movement.Velocity.y) > threshold;

            if (!isMoving && _isMoving)
            {
                _timer.Start(() => _isMoving = false);

                if (isMoving) _timer.Cancel();
            }
            else if (isMoving)
                _isMoving = true;

            return _isMoving;
        }
    }

    private void OnEnable() 
    {
        if (_movement == null || !_movement.IsValidGrid()) return;
        
        _movement.SnapOwner();
    }

    private void OnDisable()
    {
        if (_movement == null || !_movement.IsValidGrid()) return;

        _movement.ReleaseCurrentCell();
    }

    protected override void OnInitialized()
    {
        _inputManager = GetComponent<InputManager>();
        SceneFacade.Instance.BindSceneLoaded(InitializeGridMovement);

        _timer = TimerManager.Instance.CreateTimer(
            this, 0.01f, "Grid Player Movement", TimerType.Default, false);
    }

    protected override void OnMotionUpdate()
    {
        if (!animController) return;

        if (IsPaused) 
        {
            animController.IsUpdating = false;
            return;
        }

        animController.IsUpdating = IsMoving;
        animController.Input = MoveDirection2D;
    }

    private void InitializeGridMovement(Scene scene, LoadSceneMode mode) 
    {
        if (scene != SceneFacade.Instance.ActiveScene) return;

        var gridManager = GridManager;

        if (!gridManager)
        {
            Debug.LogError("GridManager is not setup");
            return;
        }

        if (_movement == null) 
        {
            var faceDirection = animController ? animController.InitialFaceDirection : MotaDirection.Down;

            _movement = new GridBasedMovement(
                gameObject, gridManager, blockableLayers, faceDirection.MotaToGeneral().EnumTo3D());
        }
        else
            _movement.SetToGrid(gridManager, blockableLayers);
    }

    protected override void OnMoveVelocityHandled(MovementResult result)
    {
        if (_movement == null || !_movement.IsValidGrid()) return;

        _movement.Move(MoveInput, moveSpeed, Time.deltaTime, IsPaused, releaseCurrentCellOnMovingStart);
    }

    public void OnSnapped(string snappedLayer, Vector3Int gridID, Vector3Int coord)
    {
        if(_movement == null || !_movement.IsValidGrid()) return;

        _movement.OnSnapped(snappedLayer, gridID, coord);
    }
}