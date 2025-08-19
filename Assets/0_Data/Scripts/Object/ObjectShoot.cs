using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class ObjectShoot<T> : ObjectT<T> where T :MonoClassBase 
{
    [SerializeField] protected float delayTime = 1;
    protected float time;

    public abstract void Shooting();

    public abstract void BulletInstance();
}
