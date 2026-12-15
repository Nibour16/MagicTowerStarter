using System.Collections.Generic;
using System.Linq;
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

        foreach(var enemy in enemies)
        {
            if (_enemies.Count <= 0 || !_enemies.Find((x) => x.Attributes == enemy.Attributes))
                _enemies.Add(enemy);
        }

        _enemies.Sort((a, b) => CompareTo(a, b));
    }

    public void Clear() => _enemies.Clear();

    private int CompareTo(MotaEnemy a, MotaEnemy b)
        => a.GetPredictedDamage(_ownerPlayer).CompareTo(b.GetPredictedDamage(_ownerPlayer));
}