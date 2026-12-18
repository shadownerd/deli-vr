using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using Random = UnityEngine.Random;

public class DropBox : MonoBehaviour
{
    public List<Block> blockList;
    public Vector3 spawnCords;
    public Vector2Int gridPosition;

    [SerializeField] private List<GameObject> balloons;

    public void DropTheBox(List<Block> blockListA, Vector3 spawnCordsA, Vector2Int gridPositionA)
    {
        blockList = blockListA;
        spawnCords = spawnCordsA;
        gridPosition = gridPositionA;
        
        balloons[Random.Range(0, balloons.Count)].SetActive(true);
        
        float dis = Vector3.Distance(transform.position, spawnCords);

        transform.DOMoveY(spawnCords.y, 7f * (1 / dis)).OnComplete(AddToGrid);
    }

    private void AddToGrid()
    {
        GridHandler.Instance.AddToGrid(blockList, gridPosition);
        Destroy(this.gameObject);
    }
}
