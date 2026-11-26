using UnityEngine;

public class NewEnemyExploder : EnemyBase
{
    private Vector3 moveDirection;
    [SerializeField] private GameObject explosionFx;

    protected override void Start()
    {
        base.Start();
        explosionFx.SetActive(false);
        moveDirection = new Vector3(1, 0, 1).normalized;
    }

    protected override void AttackPlayer()
    {
        playerHealth.TakeDamage(enemyDamagePerSecond);
        explosionFx.SetActive(true);
        explosionFx.transform.parent = null;
        Destroy(gameObject);
    }

    protected override void DamagePlayer()
    {
        
    }
    protected override void MoveEnemy()
    {
        transform.Translate(moveDirection * Time.deltaTime * enemyMovementSpeed, Space.World);
    }

    private void OnCollisionEnter(Collision other)
    {
        moveDirection = Vector3.Reflect(
            moveDirection,other.GetContact(0).normal
        );
    }
}
