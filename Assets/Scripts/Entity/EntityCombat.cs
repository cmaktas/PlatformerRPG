using UnityEngine;

public class EntityCombat : MonoBehaviour
{
    private EntityVFX entityVFX;
    public float damage = 10;
    
    [Header("Target Detection")]
    [SerializeField] private Transform targetCheck;
    [SerializeField] private float targetCheckRadius = 1;
    [SerializeField] private LayerMask targetLayer;

    private void Awake()
    {
        entityVFX = GetComponent<EntityVFX>();
    }

    public void PerformWttack()
    {
        foreach (var target in GetDetectedColliders())
        {
            IDamageable damageable = target.GetComponent<IDamageable>();
            if (damageable is null) continue;
            damageable.TakeDamage(damage, transform);
            entityVFX.CreateOnHitVFX(target.transform);
        }
    }

    protected Collider2D[] GetDetectedColliders()
    {
        return Physics2D.OverlapCircleAll(targetCheck.position, targetCheckRadius, targetLayer);
    }

    private void OnDrawGizmos()
    {
        Gizmos.DrawWireSphere(targetCheck.position, targetCheckRadius);
    }

}
