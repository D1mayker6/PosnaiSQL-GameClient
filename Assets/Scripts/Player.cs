using System;
using Management;
using UnityEngine;

public class Player : MonoBehaviour
{
    [SerializeField] private float _jumpForce;
    [SerializeField] private Transform _groundCheck;
    [SerializeField] private bool _isGrounded;
    private readonly float _groundCheckRadius = 0.1f;

    [SerializeField] private float _moveSpeed;
    [SerializeField] private float _horizontalInput;
    private Rigidbody2D _rb;

    private bool _isRightMoving = true;
    private Animator _animator;
    private SpriteRenderer _spriteRenderer;
    private readonly int _speedHash = Animator.StringToHash("Speed");
    private readonly int _isMovingHash = Animator.StringToHash("IsMoving");
    private readonly int _isGroundedHash = Animator.StringToHash("IsGrounded");

    private Vector3 _spawnPoint;

    [SerializeField] private int _blocksCount;
    public int BlocksCount
    {
        get => _blocksCount;
        private set
        {
            _blocksCount = value;
            OnCountChanged?.Invoke();
        }
    }
    [SerializeField] private int _attemptsCount;
    
    private event Action OnDied;
    public event Action OnCountChanged;

    private void Start()
    {
        _rb = GetComponent<Rigidbody2D>();
        _animator = GetComponent<Animator>();
        _spriteRenderer = GetComponent<SpriteRenderer>();
        _spawnPoint = transform.position;
        OnDied += BlocksNull;
        OnDied += SetSpawnPlayer;
    }
    
    public void SubscribeOnDied(Action handler) => OnDied += handler;

    private void Update()
    {
        _isGrounded = Physics2D.OverlapCircle(_groundCheck.position, _groundCheckRadius, 1 << LayerMask.NameToLayer("Ground"));
        if (Input.GetKeyDown(KeyCode.Space) && _isGrounded)
            _rb.AddForce(Vector2.up * _jumpForce, ForceMode2D.Impulse);
    }

    private void FixedUpdate()
    {
        _horizontalInput = Input.GetAxis("Horizontal");
        _rb.linearVelocity = new Vector2(_horizontalInput * _moveSpeed, _rb.linearVelocity.y);
        if (_horizontalInput > 0 && _isRightMoving) 
            FlipWalkAnimation();
    
        if (_horizontalInput < 0 && !_isRightMoving)
            FlipWalkAnimation();
    
        _animator.SetFloat(_speedHash, Mathf.Abs(_horizontalInput));
        _animator.SetBool(_isMovingHash, Mathf.Abs(_horizontalInput) != 0);
        _animator.SetBool(_isGroundedHash, _isGrounded);
    }

    private void FlipWalkAnimation()
    {
        _isRightMoving = !_isRightMoving;
        _spriteRenderer.flipX = !_spriteRenderer.flipX;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        switch (other.tag)
        {
            case "KillObject":
                OnDied?.Invoke();
                break;
            case "SqlOperator":
                AllBlocksCollected();
                break;
        }
    }

    private void BlocksNull()
    {
        BlocksCount = 0;;
    }

    private void SetSpawnPlayer()
    {
        transform.position = _spawnPoint;
    }

    private void AllBlocksCollected()
    {
        BlocksCount += 1;
        if(BlocksCount != SqlBricksManager.TotalCount)
            return;
        LevelManager.Instance.SetupConstructor();
    }
}
