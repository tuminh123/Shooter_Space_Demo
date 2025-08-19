using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "LineFormation", menuName = "GameData/Formation/Line")]
public class LineFormation : FormationBase
{
    public Vector3 offset = new Vector3(0,100,0);

    public override void Spawn(Transform parent)
    {
        for (int i = 0; i < count; i++)
        {
            EnemyCtrl enemy= EnemySpawn.Instance.Spawn(enemyData.objectData, parent.position, parent.rotation);
            enemy.GetEnemyHealth().ResetHealth();    
            enemy.transform.position = new Vector3(i + 1, 0, 0) * spacing+offset;
        }
    }
}
