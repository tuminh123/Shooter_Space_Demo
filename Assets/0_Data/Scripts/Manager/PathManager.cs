using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PathManager : Singleton<PathManager>
{
    [SerializeField] private List<Path> paths;

    protected override void Awake()
    {
        base.Awake();
        paths = new List<Path>();
    }

    public Path GetPath(string name)
    {
        if (paths.Count <= 0)
        {
            LoadPaths();
        }
        foreach (Path path in paths)
        {
            if (path.GetPathName() == name)
            {
                return path;
            }
        }
        return null;
    }

    protected override void LoadComponent()
    {
        base.LoadComponent();
        LoadPaths();
    }

    private void LoadPaths()
    {
        if (paths.Count > 0) return;
        Path[] pathArray = GetComponentsInChildren<Path>();
        paths = new List<Path>(pathArray);
    }
}
