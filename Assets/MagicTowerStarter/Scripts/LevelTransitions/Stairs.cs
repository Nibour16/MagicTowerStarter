using UnityEngine;
using UnityGameStarter.Gameplay.GridSystem;

public class Stairs : MonoBehaviour, IGridTriggerEvent
{
    [SerializeField] private bool isUpStair = true;

    public virtual void OnTriggered(GameObject other)
    {
        if (!other.TryGetComponent<MotaPlayer>(out _)) return;
        
        if (isUpStair)
            MagicTowerManager.Instance.NextFloor();
        else
            MagicTowerManager.Instance.LastFloor();
    }
}