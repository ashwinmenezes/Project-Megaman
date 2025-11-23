using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyManager : MonoBehaviour
{
    public List<spawn> spawns;

    //public int activeEnemyCountMax;
    public List<GameObject> enemyPool;
    public List<GameObject> activeEnemiesPool;
    public GameObject EnemyPrefab;
    public Transform enemyPoolParent;

    int EnemyPoolCountMax = 15;
    Transform player;

    public static EnemyManager instance;

    [System.Serializable]
    public struct spawn
    {
        [SerializeField] public Transform spawnPoint;
        [SerializeField] public EnemySpecs enemySpecs;
    }

    private void Awake()
    {
        instance = this;
    }

    // Start is called before the first frame update
    void Start()
    {
        enemyPool = new List<GameObject>();
        activeEnemiesPool = new List<GameObject>();

        player = GameObject.Find("Player").transform;

        GeneratePool();
        SpawnAllEnemies();
    }

    void GeneratePool()
    {
        for (int i = 0; i < EnemyPoolCountMax; i++)
        {
            GameObject go = Instantiate(EnemyPrefab, enemyPoolParent);
            go.SetActive(false);
            enemyPool.Add(go);
        }
    }

    //public void SpawnEnemy()
    //{
    //    if (activeEnemiesPool.Count < activeEnemyCountMax)  // if not enough enemies are active
    //    {
    //        GameObject go = enemyPool[enemyPool.Count - 1];
    //        activeEnemiesPool.Add(go);
    //        enemyPool.Remove(go);

    //        go.SetActive(true);
    //        go.transform.position = spawnpoints[0].position;
    //        go.GetComponent<EnemyPathfinding>().target = player;
    //    }
    //}

    public void SpawnAllEnemies()
    {
        foreach (spawn s in spawns)
        {
            GameObject go = enemyPool[enemyPool.Count - 1];
            activeEnemiesPool.Add(go);
            enemyPool.Remove(go);

            go.transform.position = s.spawnPoint.position;
            go.GetComponent<EnemyPathfinding>().target = player;

            EnemyController ec = go.GetComponent<EnemyController>();
            //ec.CanDropLedge = s.enemySpecs.CanDropLedge;
            //ec.CanJump = s.enemySpecs.CanJump;
            //ec.CanMove = s.enemySpecs.CanMove;
            //ec.CanRotateGun = s.enemySpecs.CanRotateGun;
            //ec.CanShoot = s.enemySpecs.CanShoot;

            go.SetActive(true);
        }

        //while(activeEnemiesPool.Count < activeEnemyCountMax)
        //{
        //    SpawnEnemy();
        //}
    }

    public void killEnemy(GameObject g)
    {
        g.SetActive(false);
        enemyPool.Add(g);
        activeEnemiesPool.Remove(g);
    }
}
