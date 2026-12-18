using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using UnityEngine.XR.Content.Interaction;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Transformers;

public class PackageSpawnManager : MonoBehaviour
{
    [SerializeField] private Vector2Int currentPosition;
    [SerializeField] private Transform indicatorTransform;
    [SerializeField] private int joystickStepsToMove;
    [SerializeField] private float moveTime;
    
    [SerializeField] private Transform boxDetector;
    
    [SerializeField] private GameObject boxPrefab;
    [SerializeField] private GameObject lidPrefab;
    [SerializeField] private Transform boxSpawnPoint;
    [SerializeField] private Transform lidSpawnPoint;
    [SerializeField] private GameObject fakeBox;
    
    private int horizontalStepCount;
    private int verticalStepCount;

    private Tween moveTween;
    private BoxHandler boxHandler;
    
    #region Singleton
    public static PackageSpawnManager Instance { get; private set; }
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
        SpawnBoxAndLid();
    }

    public void SetIndicatorPosition()
    {
        Vector3 position = GridHandler.Instance.GetGridPosition(currentPosition);
        position.y = GridHandler.Instance.gridSpawnHeight;
        position.y += GridHandler.Instance.gridItems[currentPosition.x, currentPosition.y].blockList.Count * GridHandler.Instance.towerBlockHeight;
        position.y += GridHandler.Instance.gridItems[currentPosition.x, currentPosition.y].spawnedTurret == null
            ? 0
            : GridHandler.Instance.towerBlockHeight;

        if (moveTween != null)
        {
            moveTween.Complete();
        }

        moveTween = indicatorTransform.DOMove(position, moveTime).SetEase(Ease.OutBack).OnComplete(() =>
        {
            moveTween = null;
        });

        int maxHelath = 0;
        int damage = 0;
        int fireRate = 0;
        int range = 0;
        int currentHealth;
        
        foreach (Block block in GridHandler.Instance.gridItems[currentPosition.x, currentPosition.y].blockList)
        {
            maxHelath += block.health;
            damage += block.damage;
            fireRate += block.fireRate;
            range += 1;
        }

        currentHealth = maxHelath;
        
        GameObject tower = GridHandler.Instance.gridItems[currentPosition.x, currentPosition.y].spawnedTurret;
        GunTower gunTower = null;
        if (tower != null)
        {
            gunTower = tower.GetComponent<GunTower>();
        }

        if (gunTower != null)
        {
            maxHelath += gunTower.initHealth;
            damage += gunTower.initDamage;
            fireRate += gunTower.initFireRate;
            range += gunTower.initRange;
            currentHealth = maxHelath;
            currentHealth -= gunTower.damageTaken;
        }
        
        StatsManager.Instance.SetStats(currentHealth, maxHelath, damage, fireRate, range);
    }


    public void OnHorizontalValueChanged(float value)
    {
        horizontalStepCount += Mathf.RoundToInt(value);
        if (Mathf.Abs(horizontalStepCount) >= joystickStepsToMove)
        {
            currentPosition.x += Mathf.Abs(horizontalStepCount) / horizontalStepCount;
            currentPosition.x = Mathf.Clamp(currentPosition.x, 0, GridHandler.Instance.gridWidth);
            horizontalStepCount = 0;
            SetIndicatorPosition();
        }
    }
    
    public void OnVerticalValueChanged(float value)
    {
        verticalStepCount += Mathf.RoundToInt(value);
        if (Mathf.Abs(verticalStepCount) >= joystickStepsToMove)
        {
            currentPosition.y += Mathf.Abs(verticalStepCount) / verticalStepCount;
            currentPosition.y = Mathf.Clamp(currentPosition.y, 0, GridHandler.Instance.gridHeight);
            verticalStepCount = 0;
            SetIndicatorPosition();
        }
    }

    public void OnSpawnButtonPressed()
    {
        boxHandler.UpdateCollidersList();
        if (boxHandler.blocks.Count == 0)
        {
            Debug.Log("cannot process empty boxes");
        }
        else if (boxHandler.GetComponent<XRSocketInteractor>().interactablesSelected.Count == 0)
        {
            Debug.Log("Cannot process a box without the lid");
        }
        else if (boxHandler.blocks.Count == 0)
        {
            Debug.Log("can cannot process empty boxes");
        }
        else
        {
            ProcessBox(boxHandler);
        }
    }

    private void ProcessBox(BoxHandler boxHandler)
    {
        if (boxHandler.isBoxShipped)
        {
            return;
        }
        
        boxHandler.attachedLid.SetParent(boxHandler.transform);
        boxHandler.isBoxShipped = true;
        Vector3 position = GridHandler.Instance.GetGridPosition(currentPosition);
        position.y = GridHandler.Instance.gridSpawnHeight;
        foreach (BlockHandler block in boxHandler.blocks)
        {
            Destroy(block.gameObject);
        }

        List<Block> blockList = new List<Block>();
        foreach (BlockHandler block in boxHandler.blocks)
        {
            blockList.Add(block.GetBlock());
        }

        boxHandler.attachedLid.GetComponent<Rigidbody>().isKinematic = true;

        GameObject fake = Instantiate(fakeBox, boxSpawnPoint.position, Quaternion.identity);
        Destroy(boxHandler.attachedLid.gameObject);
        Destroy(boxHandler.gameObject);
        
        fake.transform.DOMoveY(fake.transform.localPosition.y + 0.5f, 1f).SetEase(Ease.OutBack);
        fake.transform.DOScale(fake.transform.localScale * 1.2f, 0.5f).SetEase(Ease.InBack).OnComplete(() =>
        {
            fake.transform.DOScale(Vector3.zero, 1f).SetEase(Ease.InBack).OnComplete(() =>
            {
                DropManager.Instance.DropItem(position, blockList, currentPosition);
                GridHandler.Instance.FillGrid(currentPosition);
                Destroy(fake.gameObject);
                SpawnBoxAndLid();
            });
        });
    }
    
    private void SpawnBoxAndLid()
    {
        boxHandler = Instantiate(boxPrefab, boxSpawnPoint.position, Quaternion.identity).GetComponent<BoxHandler>();
        Instantiate(lidPrefab, lidSpawnPoint.position, Quaternion.identity);
    }
}
