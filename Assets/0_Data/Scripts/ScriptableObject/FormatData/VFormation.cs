using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "VFormation", menuName = "GameData/Formation/V")]
public class VFormation : FormationBase
{
    [Tooltip("Độ mở của chữ V (đơn vị: độ)")]
    public float angleDegree = 45f;

    public override void Spawn(Transform parent)
    {
        float angleRad = angleDegree * Mathf.Deg2Rad;

        // Xác định hướng hai nhánh chữ V
        Vector3 dirLeft = new Vector3(-Mathf.Cos(angleRad), -Mathf.Sin(angleRad), 0).normalized;
        Vector3 dirRight = new Vector3(Mathf.Cos(angleRad), -Mathf.Sin(angleRad), 0).normalized;

        // Spawn enemy, một nửa bên trái, một nửa bên phải
        for (int i = 0; i < count; i++)
        {
            // Quyết định enemy ở nhánh nào
            bool isLeft = (i % 2 == 0);
            int indexInBranch = i / 2;

            Vector3 offset = isLeft ? dirLeft * (indexInBranch * spacing)
                                    : dirRight * (indexInBranch * spacing);

            EnemyCtrl enemy = EnemySpawn.Instance.Spawn(enemyData.objectData, parent.position + offset, parent.rotation);
            enemy.GetEnemyHealth().ResetHealth();
        }
    }
}
