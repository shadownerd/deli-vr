using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Block", menuName = "VR Jam/Block")]
public class Block : ScriptableObject
{
    public int health;
    public int damage;
    public int fireRate;
    public BlockType blockType;
    public GameObject blockPrefab;
}

public enum BlockType
{
    GunTurret,
    RocketTurret,
    Damage,
    AttackSpeed,
    Health
}
