using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

public class GridHandler : MonoBehaviour
{
    [HideInInspector] public GridItem[,] gridItems;
    public int gridWidth;
    public int gridHeight;
    public float gridSpawnHeight;
    public float gridScale;
    public float towerBlockHeight;
    
    public GameObject bottomTowerPrefab;
    public GameObject middleTowerPrefab;
    public GameObject topTowerPrefab;
    
    public GameObject radarTowerPrefab;
    public GameObject gunTowerPrefab;
    public GameObject rocketTowerPrefab;
    
    [SerializeField] private Vector2 gridSpawnOffset;
    
    #region Singleton
    public static GridHandler Instance { get; private set; }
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
        InitGrid();
        TurretSpawner.Instance.StartSpawning();
    }

    private void InitGrid()
    {
        gridItems = new GridItem[gridWidth, gridHeight];
        for (int i = 0; i < gridHeight; i++)
        {
            for (int j = 0; j < gridWidth; j++)
            {
                gridItems[j, i] = new GridItem();
                gridItems[j, i].blockList = new List<Block>();
                gridItems[j, i].spawnedTurret = null;
            }
        }
    }

    public Vector3 GetGridPosition(Vector2 position)
    {
        return new Vector3((position.x * gridScale) + gridSpawnOffset.x, 0, (position.y * gridScale) + gridSpawnOffset.y);
    }

    public void FillGrid(Vector2Int cords)
    {
        gridItems[cords.x, cords.y].isPlaced = true;
    }
    
    public bool IsGridFilled(Vector2Int cords)
    {
        return gridItems[cords.x, cords.y].isPlaced;
    }

    public void AddToGrid(List<Block> blocksToAdd, Vector2Int gridIndex)
    {
        Vector3 position = GetGridPosition(gridIndex);
        for (int i = 0; i < blocksToAdd.Count; i++)
        {
            gridItems[gridIndex.x, gridIndex.y].blockList.Add(blocksToAdd[i]);
            position.y = gridSpawnHeight + (gridItems[gridIndex.x, gridIndex.y].blockList.Count - 1) * towerBlockHeight + towerBlockHeight/2;
            Transform boxT = Instantiate(blocksToAdd[i].blockPrefab, position, Quaternion.identity).transform;
            Vector3 scale = boxT.localScale;
            boxT.localScale = Vector3.zero;
            boxT.DOScale(scale, 0.5f).SetEase(Ease.OutBack);
        }

        if (gridItems[gridIndex.x, gridIndex.y].spawnedTurret != null)
        {
            TurretSpawner.Instance.UpdateTurretStats(gridIndex);
        }
        else
        {
            PackageSpawnManager.Instance.SetIndicatorPosition();
        }
    }

}

public class GridItem
{
    public List<Block> blockList;
    public bool isPlaced = false;
    public GameObject spawnedTurret;
}
