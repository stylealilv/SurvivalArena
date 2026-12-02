
using System.Collections;
using UnityEngine;

public class EnemyBurstMoveBehavior : EnemyBehavior
{
    private enum MoveState
    {
        Chase,
        Preparing,
        Burst,
        Cooldown
    }

    [Header("Movement")]
    [SerializeField] private float normalSpeed = 2f;
    [SerializeField] private float burstSpeed = 5f;

    [Header("State Duration")]
    [SerializeField] private float prepareDuration = 0.5f;
    [SerializeField] private float burstDuration = 0.8f;
    [SerializeField] private float cooldownDuration = 1.5f;

    private MoveState currentState;

    private Vector2 burstDirection;

    private Coroutine stateCoroutine;

    public override void Initialize(Enemy owner)
    {
        base.Initialize(owner);

        currentState = MoveState.Chase;

        StartStateRoutine();
    }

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

        switch (currentState)
        {
            case MoveState.Chase:

                Vector2 chaseDirection =
                    ((Vector2)player.position -
                     enemy.Rigidbody.position).normalized;

                enemy.Rigidbody.linearVelocity =
                    chaseDirection * normalSpeed;

                break;

            case MoveState.Preparing:

            case MoveState.Cooldown:

                enemy.Rigidbody.linearVelocity = Vector2.zero;

                break;

            case MoveState.Burst:

                enemy.Rigidbody.linearVelocity =
                    burstDirection * burstSpeed;

                break;
        }
    }

    private void StartStateRoutine()
    {
        if (stateCoroutine != null)
        {
            StopCoroutine(stateCoroutine);
        }

        stateCoroutine = StartCoroutine(StateRoutine());
    }

    private IEnumerator StateRoutine()
    {
        while (true)
        {
            // Chase
            currentState = MoveState.Chase;

            yield return new WaitForSeconds(2f);

            // Preparing
            currentState = MoveState.Preparing;

            enemy.Rigidbody.linearVelocity = Vector2.zero;

            Transform player = enemy.PlayerTransform;

            if (player != null)
            {
                burstDirection =
                    ((Vector2)player.position -
                     enemy.Rigidbody.position).normalized;
            }
            
            SpriteRenderer spriteRenderer = GetComponent<SpriteRenderer>();
            spriteRenderer.color = Color.red;
            yield return new WaitForSeconds(0.2f);
            spriteRenderer.color = Color.white;

            yield return new WaitForSeconds(prepareDuration);

            // Burst
            currentState = MoveState.Burst;

            yield return new WaitForSeconds(burstDuration);

            // Cooldown
            currentState = MoveState.Cooldown;

            enemy.Rigidbody.linearVelocity = Vector2.zero;

            yield return new WaitForSeconds(cooldownDuration);
        }
    }

    public override void StopBehavior()
    {
        if (enemy != null)
        {
            enemy.Rigidbody.linearVelocity = Vector2.zero;
        }
    }

    private void OnDisable()
    {
        if (stateCoroutine != null)
        {
            StopCoroutine(stateCoroutine);
            stateCoroutine = null;
        }
    }
}
