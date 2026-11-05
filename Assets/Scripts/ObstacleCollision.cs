using UnityEngine;

[RequireComponent(typeof(AABBCollider), typeof(Item))]
public class ObstacleCollision : AABBCollisionReceiver
{
    [SerializeField]
    private float _collisionZRange = 1.5f;

    protected override void HandleCollision(AABBCollider other)
    {
        if (other.TryGetComponent<PlayerAABBBody>(out var playerBody))
        {
            if (TryGetComponent<Item>(out var item))
            {
                PlayerAABBBody target = item.TargetPlayer != null ? item.TargetPlayer : playerBody;

                float zOffset = item.FakePosition.z - target.FakePosition.z;

                if (zOffset <= _collisionZRange && zOffset >= -0.5f)
                {
                    item.OnHitPlayer();
                }
            }
        }
    }
}