using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BlockHandler : MonoBehaviour
{
    [SerializeField] private Block block;

    public Block GetBlock()
    {
        return block;
    }
}
