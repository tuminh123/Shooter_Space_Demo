using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "CircleFormation", menuName = "GameData/Formation/Circle")]
public class CircleFormation : FormationBase
{
    public float radius = 2f;

    public override void Spawn(Transform parent)
    {
        float angleStep = 360f / count;
        for (int i = 0; i < count; i++)
        {
            float angle = i * angleStep * Mathf.Deg2Rad;
            Vector3 pos = parent.position + new Vector3(Mathf.Cos(angle), Mathf.Sin(angle), 0) * radius;
            EnemyCtrl enemy = EnemySpawn.Instance.Spawn(enemyData.objectData, pos, parent.rotation);
            enemy.GetEnemyHealth().ResetHealth();
        }
    }
}
