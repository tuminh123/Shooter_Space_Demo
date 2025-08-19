using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(CircleCollider2D))]
public abstract class HealthBase<T> : ObjectT<T> ,IDamageable ,IHealing ,IFactionMember where T : MonoClassBase
{
    [SerializeField] protected float maxHealth;
    [SerializeField] protected float currentHealth;

    //get
    public float MaxHealth => maxHealth;
    public float CurrentHealth => currentHealth;

    //event
    public event Action OnDeadEvent;
    public event Action OnDamageEvent;

    public abstract Faction GetFaction();
    public abstract void OnDead();

    protected override void Awake()
    {
        base.Awake();
        ResetHealth();
    }

    public void ResetHealth()
    {
        currentHealth = maxHealth;
    }

    public bool IsDead()
    {
        return currentHealth <= 0;
    }

    public void TakeDamage(float damage)
    {
        if (IsDead()) return;

        currentHealth -= damage;
        OnDamageEvent?.Invoke();

        if (currentHealth <= 0)
        {
            currentHealth = 0;
            OnDead();

            OnDeadEvent?.Invoke();
        }
    }

    public void Heal(float amount)
    {
        if (IsDead()) return;

        currentHealth += amount;
        if (currentHealth >= maxHealth) currentHealth = maxHealth;
    }
    public void SetMaxHealth(float maxHealth)
    {
        if (maxHealth < 0) return;
        this.maxHealth = maxHealth;
    }
}
