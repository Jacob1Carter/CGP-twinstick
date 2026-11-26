using Unity.VisualScripting;
using UnityEngine;

public enum EnemyType
{
    KillerSnail,
    EnemyExploder
}

public abstract class EnemyBase : MonoBehaviour
{
    [SerializeField] protected EnemyType enemyType;

    protected abstract void AttackPlayer();
    protected abstract void MoveEnemy();
    protected float enemyHealth;
    protected float enemyMovementSpeed;
    protected float enemyDamagePerSecond;
    protected float enemyAttackDistance;
    
    protected Transform playerTransform;
    protected PlayerHealth playerHealth;

    protected virtual void Start()
    {
        playerTransform = GameObject.Find("Player").GetComponent<Transform>();
        playerHealth = GameObject.Find("Player").GetComponent<PlayerHealth>();

        if (EnemySpawnManager.enemyDataMap.TryGetValue(enemyType, out EnemyStats stats))
        {
            enemyHealth = stats.EnemyHealth;
            enemyAttackDistance = stats.EnemyAttackDistance;
            enemyDamagePerSecond = stats.EnemyDamage;
            enemyMovementSpeed = stats.EnemySpeed;
        }
    }

    protected virtual void Update()
    {
        MoveEnemy();
        if (DistanceToPlayer() <= enemyAttackDistance)
        {
            AttackPlayer();
            DamagePlayer();
        }
    }

    protected float DistanceToPlayer()
    {
        return Vector3.Distance(transform.position, playerTransform.position);
    }

    protected virtual void DamagePlayer()
    {
        float damageToDeal = enemyDamagePerSecond * Time.deltaTime;
        playerHealth.TakeDamage(damageToDeal);
    }

    public void TakeDamage(float damageAmount)
    {
        enemyHealth -= damageAmount;
        if (enemyHealth <= 0f)
        {
            Destroy(gameObject);
        }
    }

    public virtual void SetEnemySpeed(float num, string method)
    {
        if (method == "set") enemyMovementSpeed = num;
        if (method == "add") enemyMovementSpeed += num;
        if (method == "mult") enemyMovementSpeed *= num;
    }
}


