using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Singleton<T> : MonoClassBase where T : MonoClassBase
{
    public static T Instance {  get; private set; }

    protected override void Awake()
    {
        base.Awake();
        Instance = this as T;
    }

}
