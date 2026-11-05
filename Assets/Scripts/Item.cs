using UnityEngine;

[RequireComponent(typeof(ObstacleCollision))]
public class Item : HasPool<Item>
{
    public Vector3 FakePosition;

    [SerializeField]
    private float _despawnZ = -10f;
    [SerializeField]
    private int _damage = 5;

    private FocalLength _focalLength;
    private SpriteRenderer _spriteRenderer;
    private PlayerAABBBody _targetPlayer;

    public PlayerAABBBody TargetPlayer => _targetPlayer;

    private void Awake()
    {
        _focalLength = FindFirstObjectByType<FocalLength>();
        _spriteRenderer = GetComponent<SpriteRenderer>();
    }

    public void Init(PlayerAABBBody player, Vector3 spawnPosition)
    {
        _targetPlayer = player;
        FakePosition = spawnPosition;

        UpdatePositionAndScale();
    }

    private void Update()
    {
        UpdatePositionAndScale();

        if (FakePosition.z < _despawnZ)
        {
            Release(this);
        }
    }

    public void UpdatePositionAndScale()
    {
        if (_focalLength == null)
        {
            _focalLength = FindFirstObjectByType<FocalLength>();
            if (_focalLength == null) return;
        }

        transform.position = _focalLength.ProjectToScreen(FakePosition);

        float scale = _focalLength.GetPerspectiveScale(FakePosition.z);
        transform.localScale = Vector3.one * scale;
    }

    public void OnHitPlayer()
    {
        if (!gameObject.activeSelf) return;

        if (PlayerHealthManager.I != null)
        {
            PlayerHealthManager.I.DamagePlayer(_damage);
        }

        Release(this);
    }

    public void SetSortingOrder(int order)
    {
        if (_spriteRenderer != null)
        {
            _spriteRenderer.sortingOrder = order;
        }
    }
}