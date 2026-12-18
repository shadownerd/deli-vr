using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using Random = UnityEngine.Random;

public class TurretSpawner : MonoBehaviour
{
    public List<GameObject> turretList;

    [SerializeField] private int initialTurretCount;
    [SerializeField] private GameObject turretPrefab;
    [SerializeField] private GameObject rocketPrefab;
    
    private float nextSpawnTime;
    
    #region Singleton
    public static TurretSpawner Instance { get; private set; }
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

    public void StartSpawning()
    {
        SetInitialTurrets();
    }

    public void AddTurrets(int turretCount)
    {
        for (int i = 0; i < turretCount; i++)
        {
            SpawnTurret(turretPrefab);
        }
    }
    
    public void AddRockets(int turretCount)
    {
        for (int i = 0; i < turretCount; i++)
        {
            SpawnTurret(rocketPrefab);
        }
    }

    private void SetInitialTurrets()
    {
        for (int i = 0; i < initialTurretCount; i++)
        {
            SpawnTurret(turretPrefab);
        }
    }

    private Vector2Int GetValidIndex()
    {
        int xIndex, zIndex;
        do
        {
            xIndex = Random.Range(0, GridHandler.Instance.gridWidth);
            zIndex = Random.Range(0, GridHandler.Instance.gridHeight);
        } while (GridHandler.Instance.gridItems[xIndex, zIndex].spawnedTurret != null);

        return new Vector2Int(xIndex, zIndex);
    }

    private void SpawnTurret(GameObject prefabToInit)
    {
        Vector2Int index = GetValidIndex();
        Vector3 position = GridHandler.Instance.GetGridPosition(index);
        position.y = GridHandler.Instance.gridSpawnHeight + GridHandler.Instance.gridItems[index.x, index.y].blockList.Count * GridHandler.Instance.towerBlockHeight;

        GameObject gunTower = Instantiate(prefabToInit, position, Quaternion.identity);
        
        if (!turretList.Contains(gunTower))
        {
            turretList.Add(gunTower);
        }
        
        GridHandler.Instance.gridItems[index.x, index.y].spawnedTurret = gunTower.gameObject;
        UpdateTurretStats(index);
    }

    public void UpdateTurretStats(Vector2Int index)
    {
        GunTower gunTower = GridHandler.Instance.gridItems[index.x, index.y].spawnedTurret.GetComponent<GunTower>();
        gunTower.towerDamage = 0;
        gunTower.towerRange = 0;
        gunTower.towerFireRate = 0;
        gunTower.towerHealth = 0;
        
        foreach (Block block in GridHandler.Instance.gridItems[index.x, index.y].blockList)
        {
            gunTower.towerDamage += block.damage;
            gunTower.towerRange += GridHandler.Instance.towerBlockHeight;
            gunTower.towerFireRate += block.fireRate;
            gunTower.towerHealth += block.health;
        }
        
        Vector3 position = GridHandler.Instance.GetGridPosition(index);
        position.y = GridHandler.Instance.gridSpawnHeight + GridHandler.Instance.gridItems[index.x, index.y].blockList.Count * GridHandler.Instance.towerBlockHeight;
        GridHandler.Instance.gridItems[index.x, index.y].spawnedTurret.transform.position = position;
        
        Vector3 towerScale = gunTower.transform.localScale;
        gunTower.transform.localScale = Vector3.zero;
        gunTower.transform.DOScale(towerScale, 1f);
        
        PackageSpawnManager.Instance.SetIndicatorPosition();
    }
}
