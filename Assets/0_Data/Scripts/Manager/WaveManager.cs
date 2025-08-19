using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WaveManager : Singleton<WaveManager>
{
    public event System.Action OnNextWave;

    [SerializeField] private FormationBase[] formations;
    [SerializeField] private Point[] spawnPoints;

    [SerializeField] private float timeBetweenWaves = 10f;

    private int waveCount = 1;
    //get
    public int WaveCount=>waveCount;


    protected override void Start()
    {
        StartCoroutine(SpawnLoop());
    }



    private IEnumerator SpawnLoop()
    {
        while (true)
        {
            yield return StartCoroutine(SpawnBeeAlienWave());
            yield return new WaitForSeconds(3);
            yield return StartCoroutine(SpawnWave_2());
            yield return new WaitForSeconds(5);
            yield return StartCoroutine(SpawnDragonFlyWave());
            waveCount++;
            OnNextWave?.Invoke();
            yield return new WaitForSeconds(timeBetweenWaves);
        }
    }

    private IEnumerator SpawnBeeAlienWave()
    {
        FormationBase formation = GetRandomFormation();
        Transform spawnPoint = GetRandomPoint();

        // Gọi formation để spawn
        formation.Spawn(spawnPoint);

        yield return null;
    }
    private IEnumerator SpawnWave_2()
    {
        for (int i = 0; i < 10; i++)
        {
            BeeAlien beeAlien = EnemySpawn.Instance.Spawn(Const.BEEALIEN, GetRandomPoint().position, Quaternion.identity) as BeeAlien;
            beeAlien.GetEnemyHealth().ResetHealth();
            yield return new WaitForSeconds(2f);
        }
        yield return null;
    }
    private IEnumerator SpawnDragonFlyWave()
    {
        for (int i = 0; i < 10; i++)
        {
            DragonFly dragonFly = EnemySpawn.Instance.Spawn(Const.DRAGONFLY, GetRandomPoint().position, Quaternion.identity) as DragonFly;
            dragonFly.GetEnemyHealth().ResetHealth();
            yield return new WaitForSeconds(5f);
        }
        yield return null;
    }

    public Transform GetRandomPoint()
    {
        return spawnPoints[Random.Range(0, spawnPoints.Length)].transform;
    }

    public FormationBase GetRandomFormation()
    {
        return formations[Random.Range(0, formations.Length)];
    }

    #region Load component
    protected override void LoadComponent()
    {
        base.LoadComponent();
        LoadFormations();
        LoadPoints();
    }

    private void LoadPoints()
    {
        if (spawnPoints.Length > 0) return;
        spawnPoints = GetComponentsInChildren<Point>();
    }

    private void LoadFormations()
    {
        if (formations.Length > 0) return;
        formations = Resources.LoadAll<FormationBase>(Const.FORMATION);
    }
    #endregion
}
