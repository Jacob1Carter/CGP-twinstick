using UnityEngine;
using UnityEngine.AI;

public class NavMeshEnemy : EnemyBase
{
    private NavMeshAgent agent;
    private Quaternion rotationOffset;

    protected override void AttackPlayer()
    {
        agent.isStopped = true;
        playerHealth.TakeDamage(100);
    }

    protected override void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        base.Start();
        agent.speed = enemyMovementSpeed;
        Quaternion initialYaw = Quaternion.Euler(0f, transform.eulerAngles.y, 0f);
        rotationOffset = Quaternion.Inverse(initialYaw) * transform.rotation;
        Debug.Log("Started");
    }

    protected override void MoveEnemy()
    {
        if (DistanceToPlayer() > enemyAttackDistance)
        {
            agent.isStopped = false;
            agent.SetDestination(playerTransform.position);
        }
    }

    void LateUpdate()
    {
        Quaternion agentYaw = Quaternion.Euler(0f, transform.eulerAngles.y, 0f);
        transform.rotation = agentYaw * rotationOffset;
        Debug.Log("NavMesh update");
    }

    public override void SetEnemySpeed(float num, string method)
    {
        if (method == "set") agent.speed = num;
        if (method == "add") agent.speed += num;
        if (method == "mult") agent.speed *= num;
    }
}
