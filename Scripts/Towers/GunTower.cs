using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class GunTower : MonoBehaviour
{
    [SerializeField] private GameObject bulletPrefab;
    
    public int initRange;
    public int initDamage;
    public int initFireRate;
    public int initHealth;
    
    [HideInInspector] public float towerRange;
    [HideInInspector] public int towerDamage;
    [HideInInspector] public int towerFireRate;
    [HideInInspector] public int towerHealth;

    [SerializeField] private Transform turretTransform;
    [SerializeField] private Transform secondaryTurretTransform;
    [SerializeField] private Transform bulletSpawnPoint;
    [SerializeField] private float turretRotateSpeed;
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private ParticleSystem smokeParticle;
    [SerializeField] private GameObject destroyParticle;

    [SerializeField] private bool isRocketTower = false;

    [SerializeField] private Image hpBarImage;
    [SerializeField] private Color colorBest;
    [SerializeField] private Color colorGood;
    [SerializeField] private Color colorBad;

    private Transform currentEnemy;
    private float currentFireTime;

    [HideInInspector] public int damageTaken;

    private void Start()
    {
        smokeParticle.Stop();
    }

    private void Update()
    {
        if(IsTurretBroken())
        {
            return;
        }

        if(currentEnemy == null || Vector3.Distance(currentEnemy.position, transform.position) > (towerRange + initRange))
        {
            currentEnemy = FindNewEnemy();
        }
        
        if (currentEnemy != null && Vector3.Distance(currentEnemy.position, transform.position) <= (towerRange + initRange))
        {
            if (secondaryTurretTransform == null)
            {
                turretTransform.LookAt(currentEnemy.position);
            }
            else
            {
                Vector3 xzPos = currentEnemy.position;
                xzPos.y = turretTransform.position.y;
                turretTransform.LookAt(xzPos);
                secondaryTurretTransform.LookAt(currentEnemy.position);
            }


            currentFireTime += Time.deltaTime;
            float nextTimeToFire = 1 / (float) (towerFireRate + initFireRate);
            if (currentFireTime >= nextTimeToFire)
            {
                SpawnBullet();
                currentFireTime = 0;
            }
        }
        else
        {
            currentFireTime = 0;
        }
    }

    private Transform FindNewEnemy()
    {
        Transform enemyTransform = null;
        Collider[] hitColliders = Physics.OverlapSphere(transform.position, towerRange + initRange);
        foreach (var hitCollider in hitColliders)
        {
            if (hitCollider.CompareTag("Enemy"))
            {
                enemyTransform = hitCollider.transform;
                if (!audioSource.isPlaying)
                {
                    audioSource.Play();
                }
                break;
            }
        }

        if (enemyTransform == null)
        {
            audioSource.Stop();
        }

        return enemyTransform;
    }
    
    private void SpawnBullet()
    {
        GameObject go = Instantiate(bulletPrefab, bulletSpawnPoint.position, bulletSpawnPoint.rotation, null);
        if (isRocketTower)
        {
            go.GetComponent<Rocket>().SetTarget(currentEnemy, towerDamage + initDamage);
        }
        else
        {
            go.GetComponent<Bullet>().SetTarget(currentEnemy, towerDamage + initDamage);
        }

    }
    
    public void TakeDamage(int damage)
    {
        damageTaken += damage;
        UpdateHpBarUI();
        if(IsTurretBroken())
        {
            Instantiate(destroyParticle, transform.position, Quaternion.identity, null);
            smokeParticle.Play();
            audioSource.Stop();
            GamestateManager.Instance.CheckForGameOver();
        }
    }

    private void UpdateHpBarUI()
    {
        int maxHealth = initHealth + towerHealth;
        float percentage = ((maxHealth - damageTaken) * 0.1f) / ((maxHealth) * 0.1f);
        hpBarImage.fillAmount = percentage;
        if (percentage < 0.35f)
        {
            hpBarImage.color = colorBad;
        }
        else if (percentage < 0.65f)
        {
            hpBarImage.color = colorGood;
        }
        else
        {
            hpBarImage.color = colorBest;
        }
    }

    public bool IsTurretBroken()
    {
        return damageTaken >= initHealth + towerHealth;
    }

    public void RepairTower()
    {
        damageTaken = 0;
        smokeParticle.Stop();
        UpdateHpBarUI();
    }
}
