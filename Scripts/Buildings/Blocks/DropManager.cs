using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using Random = UnityEngine.Random;

public class DropManager : MonoBehaviour
{
    #region Singleton
    public static DropManager Instance { get; private set; }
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

    [SerializeField] private int minDropHeight;
    [SerializeField] private int maxDropHeight;

    [SerializeField] private List<GameObject> dropPlanes;
    [SerializeField] private GameObject parcelObject;
    

    public void DropItem(Vector3 cordinates, List<Block> blockList, Vector2Int gridPosition)
    {
        int randomDirection = Random.Range(0, 2);
        int randomPosition = Random.Range(0, 2) * 2 - 1;

        Vector3 startCordinates = cordinates;
        Vector3 midCordinates = cordinates;
        Vector3 endCordinates = cordinates;

        midCordinates.y = startCordinates.y = endCordinates.y = Random.Range(minDropHeight, maxDropHeight);
        
        if (randomDirection == 0)
        {
            startCordinates.z += randomPosition * 10;
            endCordinates.z -= randomPosition * 10;
        }
        else
        {
            startCordinates.x += randomPosition * 10;
            endCordinates.x -= randomPosition * 10;
        }

        cordinates.y = GridHandler.Instance.gridSpawnHeight + GridHandler.Instance.gridItems[gridPosition.x, gridPosition.y].blockList.Count *
                       GridHandler.Instance.towerBlockHeight;

        GameObject dropPlane = Instantiate(dropPlanes[Random.Range(0, dropPlanes.Count)], startCordinates, Quaternion.identity, null);
        dropPlane.transform.LookAt(midCordinates);
        dropPlane.transform.DOMove(midCordinates, 5f).SetEase(Ease.Linear).OnComplete(() =>
        {
            DropBox dropBox = Instantiate(parcelObject, dropPlane.transform.position, Quaternion.identity).GetComponent<DropBox>();
            dropBox.DropTheBox(blockList, cordinates, gridPosition);
            
            dropPlane.transform.DOMove(endCordinates, 5f).SetEase(Ease.Linear).OnComplete(() =>
            {
                Destroy(dropPlane.gameObject);
            });
        });
    }
}
