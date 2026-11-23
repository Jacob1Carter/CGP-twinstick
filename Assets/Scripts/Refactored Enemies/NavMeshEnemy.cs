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

        if (DistanceToPlayer() > enemyAttackDistance)
        {
            agent.isStopped = false;
            agent.SetDestination(playerTransform.position);
        }
    }

    protected override void Start()
    {
        base.Start();
        agent = GetComponent<NavMeshAgent>();
        Quaternion initialYaw = Quaternion.Euler(0f, transform.eulerAngles.y, 0f);
        rotationOffset = Quaternion.Inverse(initialYaw) * transform.rotation;
    }

    void LateUpdate()
    {
        Quaternion agentYaw = Quaternion.Euler(0f, transform.eulerAngles.y, 0f);
        transform.rotation = agentYaw * rotationOffset;
    }

}
