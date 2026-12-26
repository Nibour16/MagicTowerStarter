using UnityEngine;

public class Stairs : MonoBehaviour
{
    [SerializeField] private bool isUpStair = true;

    protected virtual void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.TryGetComponent<MotaPlayer>(out _)) return;
        
        if (isUpStair)
            MagicTowerManager.Instance.NextFloor();
        else
            MagicTowerManager.Instance.LastFloor();
    }
}
