using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;
using DG.Tweening;
using UnityEngine.UI;

public class PlaneController : MonoBehaviour
{
    [SerializeField] private Vector2Int targetRadar;
    
    [SerializeField] private int minRotateDistance;
    [SerializeField] private int maxRotateDistance;

    [SerializeField] private int minSpawnDistance;
    [SerializeField] private int maxSpawnDistance;
    
    [SerializeField] private int minSpawnHeight;
    [SerializeField] private int maxSpawnHeight;

    [SerializeField] private float planeMovementSpeed;
    [SerializeField] private float planeRotationSpeed;
    
    [SerializeField] private GameObject explosionParticle;

    [SerializeField] private Vector3 rotateAngle;
    [SerializeField] private float distanceToRotate;

    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private float range;

    [SerializeField] private AudioSource planeGunAudio;

    [SerializeField] private Transform healthBarTransform;
    [SerializeField] private Image healthBarImage;
    [SerializeField] private Color colorBest;
    [SerializeField] private Color colorGood;
    [SerializeField] private Color colorBad;
    
    private float fireRate;
    private int damage;
    private int health;
    private int maxHealth;
    
    private MoveDirection moveDirection;
    private Vector3 gridCords;
    private bool isSpinningEnabled = false;
    private int rotationMultiplier;
    private Vector3 targetMovePoint;

    private bool isRotated = false;
    private bool isMoveEnabled = false;

    private Transform currentEnemy;
    private float currentFireTime;

    private bool isDestroyed = false;

    private float rotateRadius;
    
    public void SetPlane(Wave wave)
    {
        fireRate = wave.attackSpeed;
        damage = wave.enemyDamage;
        health = wave.health;
        maxHealth = wave.health;
    }

    public void SetPlane(Vector3 spawnCords, MoveDirection dir)
    {
        moveDirection = dir;
        gridCords = GridHandler.Instance.GetGridPosition(targetRadar);
        transform.position = spawnCords;
        
        if (moveDirection == MoveDirection.Horizontal)
        {
            transform.LookAt(new Vector3(gridCords.x, transform.position.y, spawnCords.z));

            if (gridCords.z < spawnCords.z && gridCords.x < spawnCords.x)
            {
                rotationMultiplier = -1;
            }
            else if (gridCords.z > spawnCords.z && gridCords.x < spawnCords.x)
            {
                rotationMultiplier = 1;
            }
            else if (gridCords.z < spawnCords.z && gridCords.x > spawnCords.x)
            {
                rotationMultiplier = 1;
            }
            else if (gridCords.z > spawnCords.z && gridCords.x > spawnCords.x)
            {
                rotationMultiplier = -1;
            }

            targetMovePoint = new Vector3(gridCords.x, transform.position.y, transform.position.z);
        }
        else
        {
            transform.LookAt(new Vector3(spawnCords.x, transform.position.y, gridCords.z));
            
            if (gridCords.x < spawnCords.x && gridCords.z < spawnCords.z)
            {
                rotationMultiplier = 1;
            }
            else if (gridCords.x > spawnCords.x && gridCords.z < spawnCords.z)
            {
                rotationMultiplier = -1;
            }
            else if (gridCords.x < spawnCords.x && gridCords.z > spawnCords.z)
            {
                rotationMultiplier = -1;
            }
            else if (gridCords.x > spawnCords.x && gridCords.z > spawnCords.z)
            {
                rotationMultiplier = 1;
            }
            
            targetMovePoint = new Vector3(transform.position.x, transform.position.y, gridCords.z);
        }
        isMoveEnabled = true;
    }

    private void Update()
    {
        if (!isMoveEnabled)
        {
            return;
        }

        if (!isSpinningEnabled)
        {
            float step = planeMovementSpeed * Time.deltaTime;
            transform.position = Vector3.MoveTowards(transform.position, targetMovePoint, step);

            float distance = Vector3.Distance(targetMovePoint, transform.position);
            
            if ( distance < 0.001f )
            {
                isSpinningEnabled = true;
                rotateRadius = Vector3.Distance(new Vector3(gridCords.x, transform.position.y, gridCords.z), transform.position);
            }
            
            if (!isRotated && distance < distanceToRotate)
            {
                isRotated = true;
                rotateAngle.y = transform.rotation.eulerAngles.y;
                rotateAngle.z *= rotationMultiplier * -1;
                transform.DORotateQuaternion(Quaternion.Euler(rotateAngle), 0.5f);
            }
        }
        
        if (isSpinningEnabled)
        {
            transform.RotateAround(gridCords, Vector3.up, planeRotationSpeed * Time.deltaTime * rotationMultiplier * (1.0f/rotateRadius));
        }
        
        if(currentEnemy == null || Vector3.Distance(currentEnemy.position, transform.position) > range || currentEnemy.GetComponent<GunTower>().IsTurretBroken())
        {
            currentEnemy = FindNewEnemy();
        }
        if (currentEnemy != null)
        {
            currentFireTime += Time.deltaTime;
            float nextTimeToFire = 1 / (float) (fireRate);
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

        Vector3 position = Camera.main.transform.position;
        position.y = healthBarTransform.position.y;
        healthBarTransform.LookAt(position);
    }
    
    private void SpawnBullet()
    {
        GameObject go = Instantiate(bulletPrefab, transform.position, Quaternion.identity, null);
        go.GetComponent<Bullet>().SetTarget(currentEnemy, damage);
    }

    public Cordinates GetSpawnCords()
    {
        float rotationDistance = Random.Range(minRotateDistance, maxRotateDistance) * 0.01f;
        float distanceCords = Random.Range(minSpawnDistance, maxSpawnDistance);

        rotationDistance *= Random.Range(0, 2) * 2 - 1;
        distanceCords *= Random.Range(0, 2) * 2 - 1;

        float spawnHeight = Random.Range(minSpawnHeight, maxSpawnHeight) * 0.01f;

        Vector3 gridPosition = GridHandler.Instance.GetGridPosition(targetRadar);

        MoveDirection direction = Random.Range(0, 2) == 0 ? MoveDirection.Horizontal : MoveDirection.Vertical;

        if (direction == MoveDirection.Horizontal)
        {
            gridPosition.z += rotationDistance;
            gridPosition.x += distanceCords;
        }
        else
        {
            gridPosition.x += rotationDistance;
            gridPosition.z += distanceCords;
        }

        gridPosition.y = spawnHeight;

        return new Cordinates(gridPosition, direction);
    }

    public void TakeDamage(int damage)
    {
        health -= damage;
        SetDamageUI();
        if (health <= 0 && !isDestroyed)
        {
            isDestroyed = true;
            Instantiate(explosionParticle, transform.position, Quaternion.identity, null);
            WaveSpawnManager.Instance.OnEnemyDestroyed(transform.position);
            Destroy(this.gameObject);
        }
    }

    private Transform FindNewEnemy()
    {
        Transform enemyTransform = null;
        Collider[] hitColliders = Physics.OverlapSphere(transform.position, range);
        foreach (var hitCollider in hitColliders)
        {
            if (hitCollider.CompareTag("Turret"))
            {
                if (!hitCollider.GetComponent<GunTower>().IsTurretBroken())
                {
                    enemyTransform = hitCollider.transform;
                    if (!planeGunAudio.isPlaying)
                    {
                        planeGunAudio.Play();
                    }
                    break;
                }
            }
        }
        
        if (enemyTransform == null)
        {
            planeGunAudio.Stop();
        }
        return enemyTransform;
    }

    private void SetDamageUI()
    {
        float percentage = (health * 0.1f) / (maxHealth * 0.1f);
        healthBarImage.fillAmount = percentage;
        if (percentage < 0.35f)
        {
            healthBarImage.color = colorBad;    
        }
        else if (percentage < 0.65f)
        {
            healthBarImage.color = colorGood;
        }
        else
        {
            healthBarImage.color = colorBest;
        }
    }
}

public enum MoveDirection
{
    Horizontal,
    Vertical
}

public class Cordinates
{
    public Vector3 spawnCords;
    public MoveDirection moveDirection;

    public Cordinates(Vector3 cords, MoveDirection dir)
    {
        spawnCords = cords;
        moveDirection = dir;
    }
}
