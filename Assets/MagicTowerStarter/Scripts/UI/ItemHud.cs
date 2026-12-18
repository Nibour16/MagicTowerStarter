using UnityEngine;
using UnityGameStarter.Gameplay.Item;

public class ItemHud : MonoBehaviour
{
    [SerializeField] private ItemUIData uiData;
    [SerializeField] private ItemData data;
    [SerializeField] private Inventory inventory;

    private void Awake() 
    {
        SetIcon();
        SetName();
        SetDescription();
    }

    private void Update() 
    {
        SetNumber();
    }

    private void SetIcon() 
    {
        if (uiData == null || !uiData.Icon) return;

        uiData.Icon.sprite = data.Icon;
    }

    private void SetName() 
    {
        if (uiData == null || !uiData.Name) return;

        uiData.Name.SetText(data.Name);
    }

    private void SetDescription() 
    {
        if (uiData == null || !uiData.Description) return;

        uiData.Description.SetText(data.Description);
    }

    private void SetNumber() 
    {
        if (uiData == null || !uiData.ItemNumber) return;

        int count = inventory.GetItemCount(data);
        uiData.ItemNumber.SetText("{0}", count);
    }
}