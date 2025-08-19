using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public abstract class FormationBase : ScriptableObject
{
    public EnemyData enemyData;
    public int count;
    public float spacing;
    public abstract void Spawn(Transform parent);
}
