using UnityEngine;
using UnityGameStarter.Gameplay.Item;

[System.Serializable]
public class InitialItem 
{
    public ItemData data;
    [Min(0)] public int value;
}

public class MotaPlayer : MotaCharacter
{
    [SerializeField] private InitialItem[] initialItems;
    [SerializeField] private Inventory inventory;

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
