
using UnityEngine;

public abstract class EnemyBehavior : MonoBehaviour
{
    protected Enemy enemy;

    // Được gọi khi Enemy khởi tạo.
    public virtual void Initialize(Enemy owner)
    {
        enemy = owner;
    }

    // Mỗi Behavior tự định nghĩa cách hoạt động.
    public abstract void TickFixedUpdate();

    // Dừng vận động khi cần thiết.
    public virtual void StopBehavior()
    {
    }
}
