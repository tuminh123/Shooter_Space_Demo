using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]

public abstract class ObjectParent<T> : MonoClassBase where T : MonoClassBase
{
    [SerializeField] protected Rigidbody2D rb2D;

    #region LoadComponent
    protected override void LoadComponent()
    {
        base.LoadComponent();
        LoadRigibody2D();
    }

    protected virtual void LoadRigibody2D()
    {
        if(rb2D != null) return;
        rb2D = GetComponent<Rigidbody2D>();
        rb2D.freezeRotation = true;
        rb2D.gravityScale = 0f;
    }
    #endregion
}
