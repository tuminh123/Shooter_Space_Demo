using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Path_1 : Path
{
    [SerializeField] private float spacing = 25f;
    public override string GetPathName()
    {
        return Const.PATH_1;
    }

    protected override void OnDrawGizmos()
    {
        base.OnDrawGizmos();
        for (int i = 0; i < points.Count; i++)
        {

            if (i % 2 == 0)
            {
                points[i].transform.position = new Vector3(i + 1, 3, 0) * spacing + offset;
            }
            else
            {
                points[i].transform.position = new Vector3(i + 1, 0, 0) * spacing + offset;
            }
            Gizmos.color = Color.red;
            Gizmos.DrawSphere(points[i].transform.position, 1f);
            Gizmos.DrawLine(points[i].transform.position, points[(i + 1) % points.Count].transform.position);
        }
    }
}
