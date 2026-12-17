using UnityEditor;
using UnityEngine;
using UnityGameStarter.UI;

public class MenuSelector : MonoBehaviour
{
    [SerializeField] private MenuOpener defaultMenuOpener;
    [SerializeField] private RectTransform[] trackingMenus;

    private RectTransform _currentOpened;
    private bool _initialized = false;
    private bool _isRefreshing = false;

    private void OnEnable() 
    {
        Open(defaultMenuOpener.TargetMenu);
        _initialized = true;
    }

    private void OnDisable() 
    {
        Close(defaultMenuOpener.TargetMenu);
        _initialized = false;
    }

    private void Update()
    {
        if (!_initialized || !_isRefreshing) return;

        foreach (var menu in trackingMenus) 
        {
            if (menu != _currentOpened)
                Close(menu);
        }

        _isRefreshing = false;
    }

    public void Open(RectTransform menu)
    {
        UIController.Instance.OpenAnyUI(menu);

        _currentOpened = menu;
        _isRefreshing = true;
    }

    public void Close(RectTransform menu)
    {
        UIController.Instance.CloseAnyUI(menu);

        if (menu == _currentOpened)
            _currentOpened = null;
    }
}
