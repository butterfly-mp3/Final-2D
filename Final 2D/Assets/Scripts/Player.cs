using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    [SerializeField] private GameObject _kickLeft;
    [SerializeField] private GameObject _kickRight;
    [SerializeField] private GameController _gameController;
    [SerializeField] private Rigidbody2D _rigidbody;
    [SerializeField] private Animator _animator;
    [SerializeField] private SpriteRenderer _spriteRenderer;
    // Add member variables to store references to this GameObject's 
    //      Rigidbody, Animator, and SpriteRenderer.
    [SerializeField] private float _speed;
    [SerializeField] private float _jump;
    [SerializeField] private float _jumpGravity;
    [SerializeField] private float _regularGravity;
    [SerializeField] private float _terminalVelocity;

    private bool _facingLeft;
    private bool _isGrounded;

    // ------------------------------------------------------------------------
    // Add a built-in UNITY METHOD that runs EVERY FRAME.
        // Detect input to move player left/right, jump, and kick
        // Change character facing with SpriteRenderer.flipX value
        // Set animation parameters 
    private void Update()
    {
        _rigidbody.linearVelocity = new Vector2(
            Input.GetAxisRaw("Horizontal") * _speed,
            _rigidbody.linearVelocity.y
        );
        
        
        if (Input.GetKeyDown("right") || Input.GetKeyDown("d"))
        {
            _facingLeft = false;
        }
        else if (Input.GetKeyDown("left") || Input.GetKeyDown("a"))
        {
            _facingLeft = true;
        }

        if (Mathf.Abs(_rigidbody.linearVelocity.x) < 0.1 || !_isGrounded)
        {
            _animator.SetBool("Walk", false);
        }
        else
        {
            _animator.SetBool("Walk", true);
        }

        _spriteRenderer.flipX = _facingLeft;

        if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow))
        {
            if (_isGrounded)
            {
                _isGrounded = false;

                _rigidbody.linearVelocity = new Vector2(
                    _rigidbody.linearVelocity.x,
                    _jump
                );
                
                _animator.SetTrigger("Jump");
            }
            else if(_rigidbody.linearVelocity.y > 0)
            {
                _rigidbody.gravityScale = _jumpGravity;
            }
            else
            {
                _rigidbody.gravityScale = _regularGravity;
            }
            
        }
        else
        {
            _rigidbody.gravityScale = _regularGravity;
        }

        if (_rigidbody.linearVelocity.y < _terminalVelocity)
        {
            _rigidbody.linearVelocityY = _terminalVelocity;
        }

        if (Input.GetKeyDown("space"))
        {
            Kick();
        }
    }
    // ------------------------------------------------------------------------
    private void Kick()
    {
        if (_facingLeft)
        {
            _kickLeft.SetActive(true);
        }
        else
        {
            _kickRight.SetActive(true);
        }
        _animator.SetTrigger("Kick");
    }

    // ------------------------------------------------------------------------
    // Use a built-in Unity method to detect COLLISION.
    // Use this to avoid allowing the Player to double jump- they should
    //      collide with an object with the Ground tag before being able to
    //      jump again.
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag.Equals("Ground"))
        {
            _isGrounded = true;
        }
    }
}   
