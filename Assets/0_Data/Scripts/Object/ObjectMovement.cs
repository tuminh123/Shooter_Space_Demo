using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class ObjectMovement<T> : ObjectT<T> where T : MonoClassBase
{
    [SerializeField] protected float speed;

    public abstract Vector3 GetDirMove();

    protected virtual void Update()
    {
        Movement();
    }

    public virtual void Movement()
    {
        if (parent == null) return;
        transform.parent.position +=  GetDirMove()* speed * Time.deltaTime;
    }
    public void SetSpeed(float speed)
    {
        this.speed = speed;
    }
    public float GetSpeed()
    {
        return speed;
    }
}
