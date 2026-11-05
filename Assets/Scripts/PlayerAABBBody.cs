using UnityEngine;

[RequireComponent(typeof(AABBCollider))]
public class PlayerAABBBody : MonoBehaviour
{
    [Header("Fake 3D Position")]
    public Vector3 FakePosition = Vector3.zero;

    [Header("Physics Settings")]
    [SerializeField]
    private float _gravity = 35f;
    [SerializeField]
    private float _laneSwitchSpeed = 12f;

    private float _verticalVelocity = 0f;
    private bool _isGrounded = true;
    private float _targetX = 0f;
    private float _groundYOffset = 0f;
    private FocalLength _focalLength;
    private AABBCollider _collider;

    public bool IsGrounded => _isGrounded;
    public bool IsFalling => !_isGrounded && _verticalVelocity < 0f;

    private void Start()
    {
        _collider = GetComponent<AABBCollider>();
        _focalLength = FindFirstObjectByType<FocalLength>();
        _groundYOffset = transform.position.y;
        FakePosition = new Vector3(transform.position.x, 0f, 0f);
        _targetX = FakePosition.x;
    }

    private void Update()
    {
        ApplyPhysics();
        UpdateVisuals();
    }

    public void Jump(float jumpForce)
    {
        if (_isGrounded)
        {
            _verticalVelocity = jumpForce;
            _isGrounded = false;
        }
    }

    public void SetTargetX(float targetX)
    {
        _targetX = targetX;
    }

    private void ApplyPhysics()
    {
        FakePosition.x = Mathf.Lerp(FakePosition.x, _targetX, Time.deltaTime * _laneSwitchSpeed);

        if (!_isGrounded)
        {
            FakePosition.y += _verticalVelocity * Time.deltaTime;
            _verticalVelocity -= _gravity * Time.deltaTime;

            if (FakePosition.y <= 0f)
            {
                FakePosition.y = 0f;
                _verticalVelocity = 0f;
                _isGrounded = true;
            }
        }
    }

    private void UpdateVisuals()
    {
        if (_focalLength != null)
        {
            Vector3 projectedPos = _focalLength.ProjectToScreen(FakePosition);
            projectedPos.y += _groundYOffset;
            transform.position = projectedPos;

            float scale = _focalLength.GetPerspectiveScale(FakePosition.z);
            transform.localScale = Vector3.one * scale;
        }

        if (_collider != null)
        {
            _collider.CalculateBounds();
        }
    }

    public void ResetBody(float startX)
    {
        FakePosition = new Vector3(startX, 0f, 0f);
        _targetX = startX;
        _verticalVelocity = 0f;
        _isGrounded = true;
        UpdateVisuals();
    }
}