using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObjectT<T> : MonoClassBase where T : MonoClassBase
{
    [SerializeField] protected T parent;

    public T GetParent()
    {
        return parent;
    }

    protected override void LoadComponent()
    {
        base.LoadComponent();
        LoadParent();
    }

    private void LoadParent()
    {
        if (parent != null) return;
        parent = GetComponentInParent<T>();
    }
}
