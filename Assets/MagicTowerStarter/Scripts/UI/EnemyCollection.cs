using System.Collections.Generic;
using UnityEngine;

public class EnemyCollection
{
    private readonly List<MotaEnemy> _enemies = new();
    private readonly MotaPlayer _ownerPlayer;

    public MotaEnemy[] Enemies => _enemies.ToArray();

    public EnemyCollection(MotaPlayer ownerPlayer) 
    {
        _ownerPlayer = ownerPlayer;
    }

    public void RefreshEnemyCollection()
    {
        Clear();

        var enemies = Object.FindObjectsByType<MotaEnemy>();

        for (int i = 0; i < enemies.Length; i++)
        {
            var lastCheckedEnemy = i > 0 ? enemies[i - 1] : null;

            if (!lastCheckedEnemy)
            {
                _enemies.Add(enemies[i]);
                continue;
            }

            if (lastCheckedEnemy.Attributes != enemies[i].Attributes)
                _enemies.Add(enemies[i]);
        }

        _enemies.Sort((a, b) => CompareTo(a, b));
    }

    public void Clear() => _enemies.Clear();

    private int CompareTo(MotaEnemy a, MotaEnemy b)
        => a.GetPredictedDamage(_ownerPlayer).CompareTo(b.GetPredictedDamage(_ownerPlayer));
}