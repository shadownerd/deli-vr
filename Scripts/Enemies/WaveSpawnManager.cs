using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using Random = UnityEngine.Random;

public class WaveSpawnManager : MonoBehaviour
{
    [SerializeField] private List<Wave> enemyWaves;

    [SerializeField] private List<GameObject> enemyPrefabs;
    [SerializeField] private int minSpawnDelay;
    [SerializeField] private int maxSpawnDelay;
    [SerializeField] private float stableSpawnDelay;
    
    [SerializeField] private int minWaveLength;
    [SerializeField] private int maxWaveLength;
    
    [SerializeField] private int waveSpawnDelay = 0;

    [SerializeField] private TMP_Text waveCountText;
    
    private float currentSpawnTime;
    private float nextSpawnTime;
    private int currentEnemyCount;
    private int currentWaveLength;
    private Cordinates spawnCords;

    private int currentWaveIndex = -1;
    private int destroyedEnemyCount = 0;

    private Stack<GameObject> rewardList;
    private GameObject currentEnemyPrefab;

    private int destroyedWaveCount = 0;

    #region Singleton
    public static WaveSpawnManager Instance { get; private set; }
    private void Awake() 
    {
        if (Instance != null && Instance != this) 
        { 
            Destroy(this); 
        } 
        else 
        { 
            Instance = this; 
        } 
    }
    #endregion
    
    private void Start()
    {
        nextSpawnTime = Random.Range(minSpawnDelay, maxSpawnDelay);
        rewardList = new Stack<GameObject>();
        currentEnemyPrefab = enemyPrefabs[Random.Range(0, enemyPrefabs.Count)];
        
        UpdateWaveCount();
    }

    private void Update()
    {
        if (currentWaveIndex < 0)
        {
            return;
        }
        currentSpawnTime += Time.deltaTime;
        if (currentSpawnTime >= nextSpawnTime && currentEnemyCount < enemyWaves[currentWaveIndex].enemyCount)
        {
            SpawnEnemy();
            currentSpawnTime = 0;
        }
    }

    private void UpdateWaveCount()
    {
        waveCountText.text = destroyedWaveCount + "/" + enemyWaves.Count;
        if (destroyedWaveCount == enemyWaves.Count)
        {
            GamestateManager.Instance.ShowGameWin();
        }
    }

    public void GetNextWave()
    {
        if (currentWaveIndex < 0 || enemyWaves[currentWaveIndex].enemyCount == destroyedEnemyCount)
        {
            currentSpawnTime = 0;
            currentEnemyCount = 0;
            destroyedEnemyCount = 0;
            nextSpawnTime = waveSpawnDelay;
            currentWaveIndex += 1;
            GetRewardList();
        }
    }

    private void GetRewardList()
    {
        if (rewardList == null)
        {
            rewardList = new Stack<GameObject>();
        }

        rewardList.Clear();
        for (int i = 0; i < enemyWaves[currentWaveIndex].rewardCount; i++)
        {
            rewardList.Push(RewardManager.Instance.GetRandomReward());
        }
    }

    private void SpawnEnemy()
    {
        currentEnemyCount++;
        PlaneController planeController = Instantiate(currentEnemyPrefab).GetComponent<PlaneController>();
        planeController.SetPlane(enemyWaves[currentWaveIndex]);
        if (currentWaveLength == 0)
        {
            spawnCords = planeController.GetSpawnCords();
            currentWaveLength = Random.Range(minWaveLength, maxWaveLength);
        }

        if (enemyWaves[currentWaveIndex].isBossWave)
        {
            planeController.transform.localScale *= enemyWaves[currentWaveIndex].bossMultiplier;
        }

        planeController.SetPlane(spawnCords.spawnCords, spawnCords.moveDirection);
        currentWaveLength--;

        if (currentWaveLength == 0)
        {
            nextSpawnTime = Random.Range(minSpawnDelay, maxSpawnDelay);
            currentEnemyPrefab = enemyPrefabs[Random.Range(0, enemyPrefabs.Count)];
        }
        else
        {
            nextSpawnTime = stableSpawnDelay;
        }

    }

    public void OnEnemyDestroyed(Vector3 position)
    {
        destroyedEnemyCount++;
        if (enemyWaves[currentWaveIndex].enemyCount - (rewardList.Count + destroyedEnemyCount) <= 0 && rewardList.Count != 0)
        {
            Instantiate(rewardList.Pop(), position, Quaternion.identity, RewardManager.Instance.rewardParent);
        }
        else
        {
            if (Random.Range(0, 2) == 0 && rewardList.Count != 0)
            {
                Instantiate(rewardList.Pop(), position, Quaternion.identity, RewardManager.Instance.rewardParent);
            }
        }

        if (destroyedEnemyCount == enemyWaves[currentWaveIndex].enemyCount)
        {
            RepairManager.Instance.AddRepair(enemyWaves[currentWaveIndex].repairsToAdd);
            TurretSpawner.Instance.AddTurrets(enemyWaves[currentWaveIndex].turretsToSpawn);
            TurretSpawner.Instance.AddRockets(enemyWaves[currentWaveIndex].rocketsToSpawn);
            destroyedWaveCount++;
            UpdateWaveCount();
        }
    }
}

[System.Serializable]
public class Wave
{
    public int enemyCount;
    public int enemyDamage;
    public int attackSpeed;
    public int health;
    public int rewardCount;
    public int repairsToAdd;
    public int turretsToSpawn;
    public int rocketsToSpawn;
    public bool isBossWave = false;
    public int bossMultiplier;
}
