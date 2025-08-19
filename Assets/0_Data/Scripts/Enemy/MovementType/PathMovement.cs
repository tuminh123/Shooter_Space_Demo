using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public  abstract class PathMovement : EnemyMovement
{
    protected int currentIndex;
    public override Vector3 GetDirMove()
    {
        string name = GetNamePath();
        Path currentPath = PathManager.Instance.GetPath(name);
        List<Point> transformList = currentPath.Points;

        if (Vector3.Distance(transform.parent.position, transformList[currentIndex].transform.position) < 0.3f)
        {
            if (currentIndex < transformList.Count - 1)
            {
                currentIndex++;
            }
            else
            {
                currentIndex = 0; // Reset to the first point if at the end
            }
        }

        return (transformList[currentIndex].transform.position - transform.parent.position).normalized;
    }
    public abstract string GetNamePath();
}
