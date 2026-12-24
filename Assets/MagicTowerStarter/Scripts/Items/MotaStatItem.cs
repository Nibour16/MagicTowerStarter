using UnityEngine;
using UnityGameStarter.Gameplay.GridSystem;

public class MotaStatItem : MonoBehaviour, IGridCollideEvent
{
    [SerializeField] private MotaAttributeType statType;
    [SerializeField] private int value;
    
    public void OnHit(GameObject other)
    {
        if (!other.TryGetComponent<MotaPlayer>(out var player)) return;

        if (statType == MotaAttributeType.Name) 
        {
            Debug.LogError("Stat type cannot be name");
            return;
        }

        var statName = CharacterAttributes.AttributeTypeToName(statType);
        player.Attributes.Data.AddAttributeValue(statName, value);
        Destroy(gameObject);
    }
}