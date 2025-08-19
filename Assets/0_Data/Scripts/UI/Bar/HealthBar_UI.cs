using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HealthBar_UI : Bar_UI
{
    [SerializeField] private ShipCtrl ship;

    protected override void Start()
    {
        base.Start();
        ship.ShipHealth.OnDamageEvent += UpdateFillBar;
        ship.ShipStat.GetLevelSystem().OnLevelUp += UpdateFillBar;
    }
    protected override void OnDestroy()
    {
        base.OnDestroy();
        ship.ShipHealth.OnDamageEvent -= UpdateFillBar;
        ship.ShipStat.GetLevelSystem().OnLevelUp -= UpdateFillBar;
    }

    protected override float GetFillAmount()
    {
        if (ship == null || ship.ShipHealth == null) return 0f;
        float currentHealth = ship.ShipHealth.CurrentHealth;
        float maxHealth = ship.ShipHealth.MaxHealth;
        return currentHealth / maxHealth;
    }

    protected override void SetTextBar()
    {
        string path = $"{ship.ShipHealth.CurrentHealth} / {ship.ShipHealth.MaxHealth}";
        textValue.SetText(path);
    }
}
