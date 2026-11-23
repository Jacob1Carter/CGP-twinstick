using UnityEngine;
using UnityEngine.EventSystems;

public class EnemyBlob : EnemyBase
{
    public float speedMult = 3f;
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
        this.transform.Translate(moveDirection * Time.deltaTime * speedMult);
    }

    private void OnCollisionEnter(Collision other)
    {
        moveDirection = Vector3.Reflect(
            moveDirection,other.GetContact(0).normal
        );
    }
}
