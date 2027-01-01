using UnityEngine;
using UnityGameStarter.Gameplay.CharacterMovement;
using UnityGameStarter.Gameplay.GridSystem;
using UnityGameStarter.Gameplay.Item;

[System.Serializable]
public class InitialItem 
{
    public ItemData data;
    [Min(0)] public int value;
}

[RequireComponent(typeof(Player2D_GridBased))]
public class MotaPlayer : MotaCharacter
{
    [SerializeField] private InitialItem[] initialItems;
    [SerializeField] private Inventory inventory;

    public GridBasedMovement Movement => GetComponent<Player2D_GridBased>().Movement;
    public Inventory Inventory => inventory;

    private void Start() 
    {
        if (!inventory) 
        {
            Debug.LogError("Inventory is not assigned!");
            return;
        }

        foreach (var item in initialItems) 
        {
            if (item.data == null) continue;
            
            inventory.AddItem(item.data, item.value, out _);
        }
    }

    protected override void Die()
    {
        Debug.Log("Player died");
        base.Die();
    }
}
