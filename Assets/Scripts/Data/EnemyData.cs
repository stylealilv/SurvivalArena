
using UnityEngine;

[CreateAssetMenu(fileName = "NewEnemyData", menuName = "Enemy/EnemyData")]
public class EnemyData : ScriptableObject
{
    [Header("Basic Information")]
    public string enemyName;
    public Sprite enemySprite;

    [Header("Enemy Stats")]
    public float maxHP;
    public float moveSpeed;
    public float damageToPlayer;
}
