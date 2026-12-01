
using System.Collections;
using UnityEngine;

[RequireComponent(typeof(EnemyHealth))]
public class Enemy : MonoBehaviour
{
    [Header("Enemy Data")]
    public EnemyData enemyData;

    [Header("Knockback Settings")]
    [SerializeField] private float knockbackDuration = 0.2f;

    private Transform player;
    private CharacterHealth characterHealth;
    private EnemyHealth enemyHealth;

    private bool initialized = false;
    private bool isKnockedBack = false;

    private Coroutine knockbackCoroutine;

    private void Start()
    {
        enemyHealth = GetComponent<EnemyHealth>();

        if (enemyData == null)
        {
            Debug.LogError("EnemyData chưa được gán!", this);
            return;
        }

        enemyHealth.Initialize(enemyData);

        initialized = true;

        FindPlayer();
    }

    private void Update()
    {
        if (player == null)
        {
            FindPlayer();
        }

        if (!initialized || player == null || isKnockedBack)
            return;

        Vector3 direction =
            (player.position - transform.position).normalized;

        transform.position +=
            direction * enemyData.moveSpeed * Time.deltaTime;
    }

    private void FindPlayer()
    {
        GameObject playerObject =
            GameObject.FindGameObjectWithTag("Player");

        if (playerObject == null) return;

        player = playerObject.transform;

        characterHealth =
            playerObject.GetComponent<CharacterHealth>();
    }

    public void ApplyKnockback(Vector2 direction, float force)
    {
        if (!initialized) return;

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

        direction = direction.normalized;

        float elapsedTime = 0f;

        while (elapsedTime < knockbackDuration)
        {
            transform.position +=
                (Vector3)(direction * force * Time.deltaTime);

            elapsedTime += Time.deltaTime;

            yield return null;
        }

        isKnockedBack = false;
        knockbackCoroutine = null;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!initialized) return;

        if (collision.CompareTag("Player") &&
            characterHealth != null)
        {
            characterHealth.TakeDamage(enemyData.damageToPlayer);
        }
    }
}
