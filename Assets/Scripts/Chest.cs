using UnityEngine;

public class Chest : MonoBehaviour, IDamageable
{
    private Animator chestAnimator;
    private Rigidbody2D chestRigidbody;
    private EntityVFX chestVFX;

    [Header("Open Details")]
    [SerializeField] private Vector2 knockBack;
    [SerializeField] private bool isOpen;

    void Awake()
    {
        isOpen = false;
        chestAnimator = GetComponentInChildren<Animator>();
        chestRigidbody = GetComponent<Rigidbody2D>();
        chestVFX = GetComponent<EntityVFX>();
    }

    public void TakeDamage(float damage, Transform damageDealer)
    {
        isOpen = true;
        chestVFX.PlayOnDamageVFX();
        chestAnimator.SetBool("chestOpen", isOpen);
        chestRigidbody.linearVelocity = knockBack;
        chestRigidbody.angularVelocity = Random.Range(-50f, 50f);
    }
}
