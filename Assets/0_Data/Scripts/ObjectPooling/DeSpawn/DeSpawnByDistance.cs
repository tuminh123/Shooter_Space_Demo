using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class DeSpawnByDistance<T> : DeSpawn<T> where T : MonoClassBase,IObjectPool
{
}
