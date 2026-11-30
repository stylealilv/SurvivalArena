
using UnityEngine;

[RequireComponent(typeof(EnemyHealth))]
public class Enemy : MonoBehaviour
{
    [Header("Enemy Data")]
    public EnemyData enemyData;

    private Transform player;
    private CharacterHealth characterHealth;
    private EnemyHealth enemyHealth;

    private bool initialized = false;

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
        // Nếu chưa tìm thấy Player thì tìm lại
        if (player == null)
        {
            FindPlayer();
        }

        if (!initialized || player == null) return;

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
