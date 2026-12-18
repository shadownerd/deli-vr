using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Rocket : MonoBehaviour
{

    [SerializeField] private float speed;
    [SerializeField] private GameObject explosionPrefab;
    
    private Transform target;
    private int damage;
    
    public void SetTarget(Transform t, int dmg)
    {
        target = t;
        damage = dmg;
    }
    
    public void Update()
    {
        if (target == null)
        {
            Instantiate(explosionPrefab, transform.position, Quaternion.identity);
            Destroy(this.gameObject);
            return;
        }
        Vector3 dir = target.position - transform.position;
        
        transform.position += dir.normalized * (speed * Time.deltaTime);
        transform.LookAt(target.position);
        
        float distanceThisFrame = speed * Time.deltaTime;

        if (dir.magnitude <= distanceThisFrame)
        {
            OnHitTarget();
            return;
        }
    }
    
    private void OnHitTarget()
    {
        Instantiate(explosionPrefab, transform.position, Quaternion.identity);
        target.GetComponent<PlaneController>().TakeDamage(damage);
        target = null;
        Destroy(this.gameObject);
    }
}
