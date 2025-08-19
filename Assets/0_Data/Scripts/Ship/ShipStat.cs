using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShipStat : MonoClassBase
{
    [Header("Level")]
    [SerializeField] private int level = 1;
    [SerializeField] private float currentExp = 0;
    [SerializeField] private float expToNextLevel = 100;
    [SerializeField] private float expMultiplier = 50;

    [Header("Stat")]
    [SerializeField] private float maxHealth = 100;
    [SerializeField] private float speed = 100;

    [SerializeField] private LevelSystem levelSystem;

    //get
    public float MaxHealth => maxHealth;
    public float Speed => speed;

    protected override void Awake()
    {
        base.Awake();
        levelSystem = new LevelSystem(level,currentExp,expToNextLevel,expMultiplier);
    }
    public LevelSystem GetLevelSystem()
    {
        return levelSystem;
    }
    public void SetMaxHealth(float maxHealth)
    {
        this.maxHealth = maxHealth;
    }
    public void SetSpeed(float speed)
    {
        this.speed = speed;
    }

}
