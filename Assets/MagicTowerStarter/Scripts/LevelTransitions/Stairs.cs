using UnityEngine;
using UnityGameStarter.Gameplay.GridSystem;

public class Stairs : MonoBehaviour, IGridTriggerEvent
{
    [SerializeField] private bool isUpStair = true;
    private bool _initialized = false;
    private static MotaPlayer _player;

    private void Start() 
    {
        if (MagicTowerManager.Instance.WasGoUpdateStair != isUpStair) 
        {
            if (_player) 
            {
                _player.Movement.Teleport(transform.position);
            }
        }

        _initialized = true;
    }

    public virtual void OnTriggered(GameObject other)
    {
        if (!_initialized || !other.TryGetComponent<MotaPlayer>(out var player)) return;

        _player = player;

        if (isUpStair)
            MagicTowerManager.Instance.NextFloor();
        else
            MagicTowerManager.Instance.LastFloor();
    }
}