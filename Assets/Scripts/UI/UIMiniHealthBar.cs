using UnityEngine;

public class UIMiniHealthBar : MonoBehaviour
{
    private Entity entity;

    void Awake()
    {
        entity = GetComponentInParent<Entity>();
    }

    private void OnEnable()
    {
        if (entity is null) return;
        entity.OnFlipped += HandleUpdate;   
    }

    private void OnDisable()
    {
        if (entity is null) return;
        entity.OnFlipped -= HandleUpdate;
    }

    private void HandleUpdate() => transform.rotation = Quaternion.identity;
    
}
