using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class BoxHandler : MonoBehaviour
{
    [SerializeField] private LayerMask layerMask;
    [SerializeField] private float detectionLength;

    public List<BlockHandler> blocks;
    public Transform attachedLid;
    public bool isBoxShipped = false;
    
    private void Start()
    {
        blocks = new List<BlockHandler>();
    }

    public void UpdateCollidersList()
    {
        Collider[] hitColliders = Physics.OverlapBox(gameObject.transform.position, Vector3.one * detectionLength, Quaternion.identity, layerMask);
        foreach (var col in hitColliders)
        {
            BlockHandler blockHandler = col.GetComponent<BlockHandler>();
            if (blockHandler != null && !blocks.Contains(col.GetComponent<BlockHandler>()))
            {
                blocks.Add(blockHandler);
            }
        }
    }

    public void OnLidAttached(SelectEnterEventArgs args)
    {
        if (attachedLid == null)
        {
            attachedLid = args.interactableObject.transform;
        }
    }
    
    public void OnLidRemoved(SelectExitEventArgs args)
    {
        attachedLid = null;
    }
}
