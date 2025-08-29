using UnityEngine;

public class PlayerCombat : EntityCombat
{
    [Header("Counter Attack Details")]
    [SerializeField] private float counterRecovery = .1f;

    public bool CounterAttackPerformed()
    {
        bool hasCountered = false;
        foreach (var target in GetDetectedColliders())
        {
            ICounterable counterable = target.GetComponent<ICounterable>();
            if (counterable is null) continue;
            if (counterable.CanBeCountered)
            {
                counterable.HandleCounterAttack();
                hasCountered = true;
            }
        }
        return hasCountered;
    }

    public float GetCounterRecoveryDuration() => counterRecovery;
}
