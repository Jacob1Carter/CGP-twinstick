using UnityEngine;
using UnityEngine.AI;

public class EarthBolt : Ability
{
    protected override void ApplyEffect(GameObject target)
    {
        base.ApplyEffect(target);

        NewEnemyExploder enemyExploder = target.GetComponentInParent<NewEnemyExploder>(); 

        if (enemyExploder != null)
        {
            enemyExploder.SetEnemySpeed(0, "set");
        }

        NavMeshAgent snailAgent = target.GetComponent<NavMeshAgent>();

        if (snailAgent != null)
        {
            snailAgent.speed = 0;
        }
    }
}
