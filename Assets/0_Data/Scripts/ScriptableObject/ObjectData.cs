using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum ObjectType
{
    None = 0,
    Enemy = 1,
    SummonObj = 2,
    Projectile = 3,
    Fx = 4,
    Weapon = 6,
    Shield = 7,
    Pickup = 8,
}

public class ObjectData<T> : ScriptableObject where T : MonoClassBase,IObjectPool
{
    public ObjectType type;
    public string nameObj;
    public T objectData;
}
