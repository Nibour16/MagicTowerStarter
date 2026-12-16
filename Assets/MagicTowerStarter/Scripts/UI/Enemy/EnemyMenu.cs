using System.Collections.Generic;
using UnityEngine;

public class EnemyMenu : MonoBehaviour
{
    [SerializeField] private MotaPlayer ownerPlayer;
    [SerializeField] private EnemyUIElement uiElementPrefab;
    [SerializeField] private Transform content;

    private EnemyCollection _collection;
    private readonly HashSet<EnemyUIElement> _uiElements = new();

    public MotaPlayer OwnerPlayer => ownerPlayer;

    private void Awake()
    {
        if (!ownerPlayer)
            ownerPlayer = FindAnyObjectByType<MotaPlayer>();

        if (!ownerPlayer)
            throw new System.ArgumentNullException("Owner Player is not defined");

        _collection = new EnemyCollection(ownerPlayer);
    }

    private void OnEnable()
    {
        _collection.RefreshEnemyCollection();
        GenerateElements();
    }

    private void OnDisable()
    {
        foreach (var element in _uiElements)
            Destroy(element.gameObject);

        _collection.Clear();
        _uiElements.Clear();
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
}
