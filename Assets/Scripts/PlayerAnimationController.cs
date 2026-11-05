using UnityEngine;
using System.Collections;

[RequireComponent(typeof(SpriteRenderer))]
public class PlayerAnimationController : MonoBehaviour
{
    [Header("Run Loop Settings")]
    [SerializeField]
    private Sprite[] _runSprites;
    [SerializeField]
    private float _runFrameRate = 0.12f;

    [Header("Action Overrides")]
    [SerializeField]
    private Sprite _jumpUpSprite;
    [SerializeField]
    private Sprite _jumpDownSprite;
    [SerializeField]
    private Sprite _moveLeftSprite;
    [SerializeField]
    private Sprite _moveRightSprite;
    [SerializeField]
    private Sprite _hitSprite;

    [Header("Override Timing")]
    [SerializeField]
    private float _moveSpriteDuration = 0.2f;
    [SerializeField]
    private float _hitSpriteDuration = 0.35f;

    private SpriteRenderer _spriteRenderer;
    private PlayerAABBBody _body;
    private int _currentRunFrame = 0;
    private float _frameTimer = 0f;
    private Coroutine _overrideCoroutine;
    private bool _isHit = false;
    private bool _isSubscribed = false;

    private void Awake()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();
        _body = GetComponent<PlayerAABBBody>();
    }

    private void OnEnable()
    {
        TrySubscribe();
    }

    private void Start()
    {
        TrySubscribe();
    }

    private void OnDisable()
    {
        Unsubscribe();
        _isHit = false;
        _overrideCoroutine = null;
    }

    private void TrySubscribe()
    {
        if (_isSubscribed) return;

        if (PlayerHealthManager.I != null)
        {
            PlayerHealthManager.I.OnPlayerDamaged += PlayHit;
            _isSubscribed = true;
        }
    }

    private void Unsubscribe()
    {
        if (_isSubscribed && PlayerHealthManager.I != null)
        {
            PlayerHealthManager.I.OnPlayerDamaged -= PlayHit;
        }
        _isSubscribed = false;
    }

    private void Update()
    {
        if (_isHit) return;
        if (_overrideCoroutine != null) return;

        if (_body != null && !_body.IsGrounded)
        {
            _spriteRenderer.sprite = _body.IsFalling ? _jumpDownSprite : _jumpUpSprite;
            return;
        }

        AnimateRun();
    }

    private void AnimateRun()
    {
        if (_runSprites == null || _runSprites.Length == 0) return;

        _frameTimer += Time.deltaTime;
        if (_frameTimer >= _runFrameRate)
        {
            _frameTimer = 0f;
            _currentRunFrame = (_currentRunFrame + 1) % _runSprites.Length;
            _spriteRenderer.sprite = _runSprites[_currentRunFrame];
        }
    }

    public void PlayMoveLeft()
    {
        if (_isHit) return;
        TriggerOverride(_moveLeftSprite, _moveSpriteDuration);
    }

    public void PlayMoveRight()
    {
        if (_isHit) return;
        TriggerOverride(_moveRightSprite, _moveSpriteDuration);
    }

    public void PlayHit()
    {
        if (_hitSprite == null) return;

        if (_overrideCoroutine != null)
        {
            StopCoroutine(_overrideCoroutine);
        }

        _overrideCoroutine = StartCoroutine(HitSpriteRoutine());
    }

    private IEnumerator HitSpriteRoutine()
    {
        _isHit = true;
        _spriteRenderer.sprite = _hitSprite;

        yield return new WaitForSecondsRealtime(_hitSpriteDuration);

        _isHit = false;
        _overrideCoroutine = null;
    }

    private void TriggerOverride(Sprite overrideSprite, float duration)
    {
        if (overrideSprite == null) return;

        if (_overrideCoroutine != null)
        {
            StopCoroutine(_overrideCoroutine);
        }

        _overrideCoroutine = StartCoroutine(OverrideSpriteRoutine(overrideSprite, duration));
    }

    private IEnumerator OverrideSpriteRoutine(Sprite overrideSprite, float duration)
    {
        _spriteRenderer.sprite = overrideSprite;
        yield return new WaitForSeconds(duration);
        _overrideCoroutine = null;
    }
}