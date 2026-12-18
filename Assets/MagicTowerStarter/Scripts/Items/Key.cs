using UnityEngine;
using UnityGameStarter.Gameplay.GridSystem;
using UnityGameStarter.Gameplay.Item;
using UnityGameStarter.Gameplay.PlayerSystem;

public class Key : BaseItem, IGridCollideEvent
{
    public void OnHit(GameObject other)
    {
        if (!other.TryGetComponent<MotaPlayer>(out var player)) return;

        var inventory = player.Inventory;

        if (!inventory) return;

        inventory.AddItem(Data, out _);

        Destroy(gameObject);
    }
}