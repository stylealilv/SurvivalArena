using UnityEngine;

[CreateAssetMenu(fileName = "NewEnemyData", menuName = "Enemy/EnemyData")]
public class EnemyData : ScriptableObject
{
    [Header("Basic Information")]
    public string enemyName;
    public Sprite enemySprite;
    public bool isBoss = false;

    [Header("Enemy Stats")]
    public float maxHP;
    public float moveSpeed;
    public float damageToPlayer;

    [Header("Reward Settings")]
    [Tooltip("Số EXP nhận được khi tiêu diệt Enemy")]
    [Min(0)]
    public int expReward = 0;

    [Tooltip("Số Gold nhận được khi tiêu diệt Enemy")]
    [Min(0)]
    public int goldReward = 0;

    [Tooltip("Tỷ lệ phần trăm rơi Crate khi Enemy bị tiêu diệt (0 - 100)")]
    [Range(0f, 100f)]
    public float crateDropChance = 0f;
}