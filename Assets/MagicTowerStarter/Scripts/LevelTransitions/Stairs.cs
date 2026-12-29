using UnityEngine;

public class Stairs : MonoBehaviour
{
    [SerializeField] private bool isUpStair = true;

    protected virtual void Trigger(GameObject other)
    {
        if (!other.TryGetComponent<MotaPlayer>(out _)) return;
        
        if (isUpStair)
            MagicTowerManager.Instance.NextFloor();
        else
            MagicTowerManager.Instance.LastFloor();
    }
}
