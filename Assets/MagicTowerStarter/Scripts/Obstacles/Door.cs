using UnityEngine;
using UnityGameStarter.Events;
using UnityGameStarter.Gameplay.GridSystem;
using UnityGameStarter.Gameplay.Item;
using UnityGameStarter.Gameplay.PlayerSystem;

public class Door : MonoBehaviour, IGridCollideEvent
{
    [SerializeField] private ItemData requiredKey;
    [SerializeField, Min(0)] private int requiredNumber = 1;
    [SerializeField] private EntityAnimationController animController;

    [SerializeField, Range(0, 1f)] private float fullyClosedNormalTime = 0.5f;

    private bool _isOpening = false;
    private AnimatorStateInfo StateInfo => animController.GetStateInfo(0);

    public void OnHit(GameObject other)
    {
        if (_isOpening || !other.TryGetComponent<MotaPlayer>(out var player)) return;

        if (requiredKey == null || player.Inventory.GetItemCount(requiredKey) >= requiredNumber) 
        {
            player.Inventory.RemoveItem(requiredKey, requiredNumber);
            animController.IsUpdating = true;
            animController.Play(StateInfo.fullPathHash, 0, 0f);
            _isOpening = true;
            EventManager.Instance.Publish(new OnPlayerPauseEvent());
        }
    }

    private void Update() 
    {
        if (_isOpening && animController && animController.IsUpdating &&
            StateInfo.normalizedTime >= fullyClosedNormalTime) 
        {
            Destroy(gameObject);
            EventManager.Instance.Publish(new OnPlayerUnpauseEvent());
        }
    }
}
