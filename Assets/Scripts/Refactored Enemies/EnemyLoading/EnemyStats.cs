using UnityEngine;

public struct EnemyStats
{
    public EnemyType EnemyType;
    
    public string EnemyName;
    public float EnemyHealth;
    public float EnemySpeed;
    public float EnemyDamage;
    public float EnemyAttackDistance;

    public EnemyStats(EnemyType eType, string eName, float eHealth, float eSpeed, float eDamage, float eAttackDistance)
    {
        EnemyType = eType;

        EnemyName = eName;
        EnemyHealth = eHealth;
        EnemySpeed = eSpeed;
        EnemyDamage = eDamage;
        EnemyAttackDistance = eAttackDistance;
    }
}
