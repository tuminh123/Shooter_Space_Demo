using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class DeSpawnByTime<T> : DeSpawn<T> where T : MonoClassBase,IObjectPool
{
    [SerializeField] protected float durationTime; 
    protected float timer;

    protected override void Start()
    {
        base.Start();
        timer = durationTime;
    }

    private void Update()
    {
        timer -= Time.deltaTime;
        if(timer <= 0f)
        {
            DoDeSpawn();
            timer = durationTime; 
        }
    }
}
