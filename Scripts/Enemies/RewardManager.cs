using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public class RewardManager : MonoBehaviour
{
    #region Singleton
    public static RewardManager Instance { get; private set; }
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

    public Transform rewardParent;
    [SerializeField] private List<GameObject> rewards;

    public GameObject GetRandomReward()
    {
        return rewards[Random.Range(0, rewards.Count)];
    }
}
