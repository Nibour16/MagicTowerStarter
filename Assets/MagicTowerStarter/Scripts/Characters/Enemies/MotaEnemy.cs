using UnityEngine;
using UnityGameStarter.Gameplay.GridSystem;

public class MotaEnemy : MotaCharacter, IGridCollideEvent
{
    public void OnHit(GameObject other)
    {
        if (!other.TryGetComponent<MotaPlayer>(out var player)) return;

        var damage = GetPredictedDamage(player);

        if (player.Attributes.HP > damage)
        {
            player.OnDamageReceived(damage);
            player.Attributes.GOLD += Attributes.GOLD;
            Die();
        }
        else
            Debug.Log($"Unable to defeat {Attributes.name}");
    }

    public int GetPredictedDamage(MotaPlayer player) 
        => DamageCalculator.PredictBattleDamage(Attributes, player.Attributes);
}
