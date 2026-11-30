using UnityEngine;

public class Enemy : MonoBehaviour
{
    public EnemyData enemyData;
    private GameObject player;
    private PlayerHP playerHp;

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        if(player != null)
        {
            playerHp = player.GetComponent<PlayerHP>();
        }
    }

    void Update()
    {
        if(player != null)
        {
            Vector3 dir = (player.transform.position - transform.position).normalized;
            transform.position += dir * enemyData.moveSpeed * Time.deltaTime;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") && playerHp != null)
        {
            playerHp.TakeDamage(enemyData.damageToPlayer);
            Destroy(gameObject);
        }
    }
}   