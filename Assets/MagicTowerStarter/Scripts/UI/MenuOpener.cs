using UnityEngine;
using UnityGameStarter.UI;
using UnityGameStarter.UI.Button;

public class MenuOpener : ButtonBehaviour
{
    [SerializeField] private RectTransform targetMenu;
    public RectTransform TargetMenu => targetMenu;

    private MenuSelector _menuSelector;

    private void Awake()
    {
        _menuSelector = GetComponentInParent<MenuSelector>();
    }

    public override void OnButtonClick<T>(T eventData)
    {
        if (!_menuSelector) return;
        
        if (targetMenu.gameObject.activeSelf)
            _menuSelector.Close(targetMenu);
        else
            _menuSelector.Open(targetMenu);
    }
}