using UnityEngine;
using UnityEngine.AI;

public class FrostBolt : Ability
{
    [SerializeField] private float slowSpeed;

    protected override void ApplyEffect(GameObject target)
    {
        base.ApplyEffect(target);

        NewEnemyExploder enemyExploder = target.GetComponentInParent<NewEnemyExploder>(); 

        if (enemyExploder != null)
        {
            enemyExploder.SetEnemySpeed(slowSpeed, "mult");
        }

        NavMeshAgent snailAgent = target.GetComponent<NavMeshAgent>();

        if (snailAgent != null)
        {
            snailAgent.speed *= slowSpeed;
        }
    }
}
