using JetBrains.Annotations;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(CircleCollider2D))]
public abstract class DamageBase<T> : ObjectT<T>, IFactionMember where T : MonoClassBase
{
    [SerializeField] protected float damageAmount;

    public abstract Faction GetFaction();

    protected virtual void OnTriggerEnter2D(Collider2D collision)
    {
        var damageable = collision.GetComponent<IDamageable>();
        var targetFaction = collision.GetComponent<IFactionMember>();
        bool isSameFaction = targetFaction.GetFaction() == this.GetFaction();

        if (damageable == null || targetFaction == null) return;
        if (isSameFaction) return;
        Debug.Log(isSameFaction);

        damageable.TakeDamage(damageAmount);

        SetDamage();
    }
    public abstract void SetDamage();
}
