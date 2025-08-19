using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "New Enemy", menuName = "Data/Enemy")]
public class EnemyData : ObjectData<EnemyCtrl>
{
    public float speed ;
    public float maxHealth;
    public float damage;
}
