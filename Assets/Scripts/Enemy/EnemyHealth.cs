using UnityEngine;

public class EnemyHealth : EntityHealth
{
    private Enemy enemy => GetComponent<Enemy>();
    
    public override void TakeDamage(float damage, Transform damageDealer)
    {
        base.TakeDamage(damage, damageDealer);
        if (isDead) return;
        // if (damageDealer.GetComponent<>(Player)?).
        if (damageDealer.CompareTag("Player"))
        {
            enemy.EnterBattleState(damageDealer);
        }  
    }

}
