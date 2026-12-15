using UnityEngine;
using UnityGameStarter.UI;
using UnityGameStarter.UI.Button;

public enum InitialMenuOpenCloseState 
{
    Default,
    AlwaysOpen,
    AlwaysClose
}

public class MenuOpener : ButtonBehaviour
{
    [SerializeField] private RectTransform targetMenu;
    [SerializeField] private InitialMenuOpenCloseState initialMenuOpenCloseState;

    private void OnEnable() 
    {
        switch (initialMenuOpenCloseState) 
        {
            case InitialMenuOpenCloseState.AlwaysOpen:
                OpenMenu();
                break;
            case InitialMenuOpenCloseState.AlwaysClose:
                CloseMenu();
                break;
        }
    }

    public override void OnButtonClick<T>(T eventData)
    {
        if (targetMenu.gameObject.activeSelf)
            CloseMenu();
        else
            OpenMenu();
    }

    private void OpenMenu()
    {
        if (UIController.Instance.TryGetUI<RectTransform>(OwnerRoot, targetMenu.name, out var ui))
            UIController.Instance.OpenUI(OwnerRoot, ui);
        else
            targetMenu.gameObject.SetActive(true);
    }

    private void CloseMenu() 
    {
        if (UIController.Instance.TryGetUI<RectTransform>(OwnerRoot, targetMenu.name, out var ui))
            UIController.Instance.CloseUI(OwnerRoot, ui);
        else
            targetMenu.gameObject.SetActive(false);
    }
}