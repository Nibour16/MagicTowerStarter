using UnityEngine;
using UnityGameStarter.Gameplay.GridSystem;
using UnityGameStarter.Gameplay.Item;
using UnityGameStarter.Gameplay.PlayerSystem;

public class Key : BaseItem, IGridCollideEvent
{
    public void OnHit(GameObject other)
    {
        if (!other.TryGetComponent<PlayerController>(out var player)) return;

        var inventory = player.GameplayUIRoot.GetComponentInChildren<Inventory>(true);

        if (!inventory) return;

        inventory.AddItem(this, out _);

        Destroy(gameObject);
    }
}