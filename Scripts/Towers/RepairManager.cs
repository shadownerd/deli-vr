using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class RepairManager : MonoBehaviour
{
    #region Singleton
    public static RepairManager Instance { get; private set; }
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
    
    [HideInInspector] public int repairdsAvaialable;
    
    [SerializeField] private TMP_Text repairsText;
    [SerializeField] private float repairCoolDown;

    private bool canRepair = true;
    
    private void Start()
    {
        SetRepairUI();
    }

    private void SetRepairUI()
    {
        repairsText.text = repairdsAvaialable.ToString();
    }

    public void AddRepair(int repairsCount)
    {
        repairdsAvaialable += repairsCount;
        SetRepairUI();  
    }

    public void Repair()
    {
        if (canRepair)
        {
            Debug.Log(TurretSpawner.Instance.turretList.Count);
            canRepair = false;
            repairdsAvaialable--;
            SetRepairUI();

            foreach (GameObject gunTower in TurretSpawner.Instance.turretList)
            {
                gunTower.GetComponent<GunTower>().RepairTower();
            }

            StartCoroutine(WaitForRepairTime());
        }
    }

    IEnumerator WaitForRepairTime()
    {
        yield return new WaitForSecondsRealtime(repairCoolDown);
        canRepair = true;
    }
}
