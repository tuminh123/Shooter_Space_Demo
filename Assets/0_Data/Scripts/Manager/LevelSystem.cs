using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

[System.Serializable]
public class LevelSystem 
{
    public event System.Action OnLevelUp;
    public event System.Action OnExpChange;

    //Value
    [SerializeField] private int level ;
    [SerializeField] private float currentExp ;
    [SerializeField] private float expToNextLevel ;
    [SerializeField] private float expMultiplier;

    public LevelSystem(int level, float currentExp, float expToNextLevel, float expMultiplier)
    {
        this.level = level;
        this.currentExp = currentExp;
        this.expToNextLevel = expToNextLevel;
        this.expMultiplier = expMultiplier;
    }

    public void AddExp(int amount)
    {
        if (IsMaxLevel()) return;
        currentExp += amount;
        if (currentExp >= expToNextLevel)
        {
            level++;
            currentExp -= expToNextLevel;
            expToNextLevel = CalculateExpToNextLevel();
            OnLevelUp?.Invoke();
        }
        OnExpChange?.Invoke();
    }

    private float CalculateExpToNextLevel()
    {
        return Mathf.Round( expToNextLevel + expToNextLevel * (expMultiplier / 100) );
    }

    public int GetCurrentLevel()
    {
        return level;
    }
    public float GetExpNormalized()
    {
        return currentExp / expToNextLevel;
    }
    public float GetCurrentExp()
    {
        return currentExp;
    }

    public float GetExpToNextLevel()
    {
        return expToNextLevel;
    }

    public bool IsMaxLevel()
    {
        return level >= 100;
    }
}
