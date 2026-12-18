using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class StatsManager : MonoBehaviour
{
    #region Singleton
    public static StatsManager Instance { get; private set; }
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

    [SerializeField] private TMP_Text statsText;


    public void SetStats(int health, int maxHealth, int damage, int fireRate, int range)
    {
        string text = "";
        if (maxHealth == 0)
        {
            text += "-" + "\n";
        }
        else
        {
            text += health + "/" + maxHealth + "\n";
        }
        if (damage == 0)
        {
            text += "-" + "\n";
        }
        else
        {
            text += damage + "\n";
        }
        if (fireRate == 0)
        {
            text += "-" + "\n";
        }
        else
        {
            text += fireRate + "\n";
        }
        if (range == 0)
        {
            text += "-" + "\n";
        }
        else
        {
            text += range + "\n";
        }

        statsText.text = text;
    }
}
