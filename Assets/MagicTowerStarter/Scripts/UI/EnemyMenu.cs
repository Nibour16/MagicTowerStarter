using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityGameStarter.Gameplay.UI.Menu;

public class EnemyMenu : PauseMenuBehaviour
{
    [SerializeField] private MotaPlayer ownerPlayer;
    private readonly List<MotaEnemy> _enemies = new();

    public override void Init()
    {
        base.Init();

        if (!ownerPlayer)
            ownerPlayer = FindAnyObjectByType<MotaPlayer>();

        if (!ownerPlayer)
            throw new System.ArgumentNullException("Owner Player is not defined");
    }

    public override void OnOpened()
    {
        base.OnOpened();
        RefreshEnemyCollection();
    }

    public override void OnClosed()
    {
        base.OnClosed();
        _enemies.Clear();
    }

    private void RefreshEnemyCollection() 
    {
        _enemies.Clear();

        var enemies = FindObjectsByType<MotaEnemy>();

        for(int i = 0; i < enemies.Length; i++) 
        {
            var lastCheckedEnemy = i > 0? enemies[i - 1] : null;

            if (!lastCheckedEnemy) 
            {
                _enemies.Add(enemies[i]);
                continue;
            }

            if (lastCheckedEnemy.Attributes != enemies[i].Attributes)
                _enemies.Add(enemies[i]);
        }

        _enemies.Sort((a, b) => CompareTo(a,b));
    }

    private int CompareTo(MotaEnemy a, MotaEnemy b)
        => a.GetPredictedDamage(ownerPlayer).CompareTo(b.GetPredictedDamage(ownerPlayer));
}
