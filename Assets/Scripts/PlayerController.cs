using UnityEngine;

[RequireComponent(typeof(PlayerAABBBody))]
public class PlayerController : MonoBehaviour
{
    [SerializeField]
    private float[] _laneXPositions = new float[3] { -2f, 0f, 2f };
    [SerializeField]
    private float _jumpForce = 15f;
    [SerializeField]
    private float _regenPerSecond = 1f;

    private int _currentLane = 1;
    private PlayerAABBBody _body;
    private PlayerAnimationController _anim;

    private void Start()
    {
        _body = GetComponent<PlayerAABBBody>();
        _anim = GetComponent<PlayerAnimationController>();
        _body.SetTargetX(_laneXPositions[_currentLane]);
    }

    private void Update()
    {
        HandleInput();
        HandleRegeneration();
    }

    private void HandleInput()
    {
        if (Input.GetKeyDown(KeyCode.LeftArrow) || Input.GetKeyDown(KeyCode.A))
        {
            if (_currentLane > 0)
            {
                _currentLane--;
                _body.SetTargetX(_laneXPositions[_currentLane]);
                if (_anim != null) _anim.PlayMoveLeft();
            }
        }
        if (Input.GetKeyDown(KeyCode.RightArrow) || Input.GetKeyDown(KeyCode.D))
        {
            if (_currentLane < _laneXPositions.Length - 1)
            {
                _currentLane++;
                _body.SetTargetX(_laneXPositions[_currentLane]);
                if (_anim != null) _anim.PlayMoveRight();
            }
        }

        if (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.W))
        {
            _body.Jump(_jumpForce);
        }
    }

    private void HandleRegeneration()
    {
        if (PlayerHealthManager.I != null)
        {
            PlayerHealthManager.I.HealPlayer(_regenPerSecond * Time.deltaTime);
        }
    }

    public void Respawn()
    {
        _currentLane = 1;
        _body.ResetBody(_laneXPositions[_currentLane]);
    }
}