using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    [SerializeField] private float bulletSpeed;
    [SerializeField] private bool isEnemyBullet = false;
    
    private Transform target;
    private int damage;

    public void SetTarget(Transform t, int dmg)
    {
        target = t;
        damage = dmg;
    }

    private void Update()
    {
        if (target == null)
        {
            Destroy(this.gameObject);
            return;
        }

        Vector3 dir = target.position - transform.position;
        float distanceThisFrame = bulletSpeed * Time.deltaTime;

        if (dir.magnitude <= distanceThisFrame)
        {
            OnHitTarget();
            return;
        }
        
        transform.Translate(dir.normalized * distanceThisFrame, Space.World);
        transform.LookAt(target.position);
    }

    private void OnHitTarget()
    {
        if (isEnemyBullet)
        {
            target.GetComponent<GunTower>().TakeDamage(damage);
        }
        else
        {
            target.GetComponent<PlaneController>().TakeDamage(damage);
        }

        target = null;
        Destroy(this.gameObject);
    }
}
