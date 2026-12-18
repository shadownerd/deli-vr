using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

public class GamestateManager : MonoBehaviour
{
    [SerializeField] private CanvasGroup gameStartCanvas;
    [SerializeField] private CanvasGroup gameOverCanvas;
    [SerializeField] private CanvasGroup winCanvas;
    
    [SerializeField] private Transform[] startButtons;

    #region Singleton
    public static GamestateManager Instance { get; private set; }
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
        foreach (var t in startButtons)
        {
            t.localScale = Vector3.zero;
        }
    }

    public void StartGame()
    {
        gameStartCanvas.DOFade(0, 1f);
        gameStartCanvas.blocksRaycasts = false;
        foreach (var t in startButtons)
        {
            t.DOScale(Vector3.one, 1f).SetEase(Ease.OutBack);
        }
    }

    public void OnGameOver()
    {
        gameOverCanvas.DOFade(1, 1f);
    }

    public void CheckForGameOver()
    {
        int turretCount = 0;
        int brokenTurretCount = 0;
        foreach (GameObject towerObject in TurretSpawner.Instance.turretList)
        {
            GunTower tower = towerObject.GetComponent<GunTower>();
            turretCount += 1;
            brokenTurretCount += tower.IsTurretBroken() ? 1 : 0;
        }

        if (RepairManager.Instance.repairdsAvaialable == 0 && turretCount == brokenTurretCount)
        {
            OnGameOver();
        }
    }

    public void ShowGameWin()
    {
        foreach (var t in startButtons)
        {
            t.DOScale(Vector3.zero, 1f).SetEase(Ease.InBack);
        }
        winCanvas.DOFade(1, 1f);
    }
}
