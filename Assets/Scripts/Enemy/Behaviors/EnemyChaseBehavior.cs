
using UnityEngine;

public class EnemyChaseBehavior : EnemyBehavior
{
    public override void TickFixedUpdate()
    {
        if (enemy == null)
            return;

        Transform player = enemy.PlayerTransform;

        if (player == null)
        {
            enemy.Rigidbody.linearVelocity = Vector2.zero;
            return;
        }

        Vector2 direction =
            ((Vector2)player.position - enemy.Rigidbody.position).normalized;

        enemy.Rigidbody.linearVelocity =
            direction * enemy.MoveSpeed;
    }

    public override void StopBehavior()
    {
        if (enemy != null)
        {
            enemy.Rigidbody.linearVelocity = Vector2.zero;
        }
    }
}
