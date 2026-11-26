using System.Globalization;
using UnityEngine;
using UnityEngine.EventSystems;

public class EnemyBlob : EnemyBase
{
    protected float moveSpeed = 3f;
    [SerializeField] private Vector3 moveDirection;
    [SerializeField] private GameObject explosionFx;

    private Transform enemyTransform;

    protected override void AttackPlayer()
    {
        playerHealth.TakeDamage(enemyDamagePerSecond);
        explosionFx.SetActive(true);
        explosionFx.transform.parent = null;
        Destroy(gameObject);
    }


    protected override void Update()
    {
        base.Update();
        transform.Translate(moveDirection * Time.deltaTime * moveSpeed);
    }

    protected override void MoveEnemy()
    {
        if (DistanceToPlayer() > enemyAttackDistance)
        {
            
        }
    }

    private void OnCollisionEnter(Collision other)
    {
        moveDirection = Vector3.Reflect(
            moveDirection,other.GetContact(0).normal
        );
    }

    public void setSpeed(float num, string method)
    {
        if (method == "set") moveSpeed = num;
        if (method == "add") moveSpeed += num;
        if (method == "mult") moveSpeed *= num;
    }
}
