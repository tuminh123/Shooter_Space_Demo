using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DeSpawn<T> : MonoClassBase where T : MonoClassBase,IObjectPool 
{
    [SerializeField] protected T parent;
    protected SpawnBase<T> spawn;
    protected bool isSpawn = true;

    protected override void Awake()
    {
        base.Awake();
        spawn = SpawnBase<T>.Instance;
    }

    public virtual void DoDeSpawn()
    {
        if (spawn == null || isSpawn==false || parent == null) return;
        spawn.DeSpawn(parent);
    }

    #region Load Component
    protected override void LoadComponent()
    {
        base.LoadComponent();
        if (parent != null) return;
        parent = GetComponentInParent<T>();
    }
    #endregion
}
