using System.Collections.Generic;

public class CollisionManager : Singleton<CollisionManager>
{
    private readonly List<AABBCollider> _colliders = new();

    public void Register(AABBCollider collider)
    {
        if (!_colliders.Contains(collider))
            _colliders.Add(collider);
    }

    public void Unregister(AABBCollider collider)
    {
        if (_colliders.Contains(collider))
            _colliders.Remove(collider);
    }

    public void FixedUpdate()
    {
        for (int i = 0; i < _colliders.Count; i++)
        {
            var colliderA = _colliders[i];
            if (colliderA == null || !colliderA.gameObject.activeSelf) continue;

            for (int j = i + 1; j < _colliders.Count; j++)
            {
                var colliderB = _colliders[j];
                if (colliderB == null || !colliderB.gameObject.activeSelf) continue;

                if (Overlaps(colliderA, colliderB))
                {
                    colliderA.OnCollision(colliderB);

                    if (colliderA.gameObject.activeSelf)
                    {
                        colliderB.OnCollision(colliderA);
                    }
                }
            }
        }
    }

    bool Overlaps(AABBCollider a, AABBCollider b)
    {
        return a.Min.x <= b.Max.x && b.Min.x <= a.Max.x &&
               a.Min.y <= b.Max.y && b.Min.y <= a.Max.y;
    }
}