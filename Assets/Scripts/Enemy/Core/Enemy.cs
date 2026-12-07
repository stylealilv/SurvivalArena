using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(EnemyHealth))]
public class Enemy : MonoBehaviour
{
    [Header("Enemy Data")]
    [SerializeField] private EnemyData enemyData;

    [Header("Behavior")]
    [SerializeField] private EnemyBehavior behavior;

    [Header("Contact Damage")]
    [SerializeField] private float damageInterval = 1f;

    [Header("Knockback Settings")]
    [SerializeField] private float knockbackDuration = 0.2f;

    private Rigidbody2D rb;
    private EnemyHealth enemyHealth;

    private Transform player;
    private CharacterHealth characterHealth;

    private bool isInitialized;
    private bool isKnockedBack;

    private Coroutine damageCoroutine;
    private Coroutine knockbackCoroutine;

    // Các thuộc tính để Behavior có thể truy cập.
    public Rigidbody2D Rigidbody => rb;
    public Transform PlayerTransform => player;

    public float MoveSpeed =>
        enemyData != null ? enemyData.moveSpeed : 0f;

    public EnemyHealth Health => enemyHealth;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        enemyHealth = GetComponent<EnemyHealth>();

        if (behavior == null)
        {
            behavior = GetComponent<EnemyBehavior>();
        }
    }

    private void Start()
    {
        if (!isInitialized)
        {
            Initialize(enemyData);
        }
    }

    public void Initialize(EnemyData data, float hpMultiplier = 1f)
    {
        if (data == null)
        {
            Debug.LogError("EnemyData chưa được gán!", this);
            return;
        }

        enemyData = data;

        enemyHealth.Initialize(enemyData, hpMultiplier);

        if (behavior == null)
        {
            behavior = GetComponent<EnemyBehavior>();
        }

        if (behavior == null)
        {
            Debug.LogError(
                "Enemy chưa được gắn EnemyBehavior!",
                this
            );
            return;
        }

        FindPlayer();

        behavior.Initialize(this);

        isInitialized = true;
    }

    private void FixedUpdate()
    {
        if (!isInitialized || enemyHealth.IsDead)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        if (isKnockedBack)
            return;

        if (player == null)
        {
            FindPlayer();
        }

        behavior.TickFixedUpdate();
    }

    private void FindPlayer()
    {
        GameObject playerObject =
            GameObject.FindGameObjectWithTag("Player");

        if (playerObject == null)
            return;

        player = playerObject.transform;

        characterHealth =
            playerObject.GetComponent<CharacterHealth>();
    }

    public void ApplyKnockback(Vector2 direction, float force)
    {
        if (!isInitialized || enemyHealth.IsDead)
            return;

        if (knockbackCoroutine != null)
        {
            StopCoroutine(knockbackCoroutine);
        }

        knockbackCoroutine = StartCoroutine(
            KnockbackRoutine(direction, force)
        );
    }

    private IEnumerator KnockbackRoutine(
        Vector2 direction,
        float force)
    {
        isKnockedBack = true;

        behavior.StopBehavior();

        direction = direction.normalized;

        rb.linearVelocity = direction * force;

        yield return new WaitForSeconds(knockbackDuration);

        rb.linearVelocity = Vector2.zero;

        isKnockedBack = false;
        knockbackCoroutine = null;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.transform.root.CompareTag("Player"))
            return;

        if (player == null)
        {
            player = collision.transform.root;

            characterHealth =
                player.GetComponent<CharacterHealth>();
        }

        if (damageCoroutine == null && isInitialized)
        {
            damageCoroutine = StartCoroutine(
                ContactDamageRoutine()
            );
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (!collision.transform.root.CompareTag("Player"))
            return;

        if (damageCoroutine != null)
        {
            StopCoroutine(damageCoroutine);
            damageCoroutine = null;
        }
    }

    private IEnumerator ContactDamageRoutine()
    {
        while (true)
        {
            if (characterHealth != null)
            {
                characterHealth.TakeDamage(
                    enemyData.damageToPlayer
                );
            }

            yield return new WaitForSeconds(damageInterval);
        }
    }

    private void OnDisable()
    {
        if (damageCoroutine != null)
        {
            StopCoroutine(damageCoroutine);
            damageCoroutine = null;
        }

        if (knockbackCoroutine != null)
        {
            StopCoroutine(knockbackCoroutine);
            knockbackCoroutine = null;
        }

        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
        }

        isKnockedBack = false;
    }
}