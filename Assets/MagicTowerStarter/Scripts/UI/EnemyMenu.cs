using System.Collections.Generic;
using UnityEngine;
using UnityGameStarter.Gameplay.UI.Menu;

public class EnemyMenu : PauseMenuBehaviour
{
    [SerializeField] private MotaPlayer ownerPlayer;
    [SerializeField] private EnemyUIElement uiElementPrefab;
    [SerializeField] private Transform content;

    private EnemyCollection _collection;

    private readonly HashSet<EnemyUIElement> _uiElements = new();

    public override void Init()
    {
        base.Init();

        if (!ownerPlayer)
            ownerPlayer = FindAnyObjectByType<MotaPlayer>();

        if (!ownerPlayer)
            throw new System.ArgumentNullException("Owner Player is not defined");

        _collection = new EnemyCollection(ownerPlayer);
    }

    public override void OnOpened()
    {
        base.OnOpened();

        _collection.RefreshEnemyCollection();
        GenerateElements();
    }

    public override void OnClosed()
    {
        base.OnClosed();

        _collection.Clear();
        Clear();
    }

    private void GenerateElements() 
    {
        foreach (var enemy in _collection.Enemies) 
        {
            var element = Instantiate(uiElementPrefab, content);
            element.Enemy = enemy;
            _uiElements.Add(element);
        }
    }

    private void Clear() 
    {
        foreach (var element in _uiElements)
            Destroy(element);

        _uiElements.Clear();
    }
}
