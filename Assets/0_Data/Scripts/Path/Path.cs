using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class Path : MonoClassBase
{
    [SerializeField] protected List<Point> points ;
    [SerializeField] protected Vector3 offset;

    //get
    public List<Point> Points=>points ;

    public abstract string GetPathName(); 

    protected virtual void OnDrawGizmos()
    {
        if (points.Count <= 0) return;
    }
    protected override void LoadComponent()
    {
        base.LoadComponent();
        LoadPoint();
    }

    private void LoadPoint()
    {
        if (points.Count > 0) return;
        Point[] pointArray = GetComponentsInChildren<Point>();
        points = new List<Point>(pointArray);
    }
}
