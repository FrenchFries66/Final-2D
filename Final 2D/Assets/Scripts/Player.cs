using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    [SerializeField] private GameObject _kickLeft;
    [SerializeField] private GameObject _kickRight;
    [SerializeField] private GameController _gameController;
    // Add member variables to store references to this GameObject's 
    //      Rigidbody, Animator, and SpriteRenderer.
    [SerializeField] private Rigidbody2D _rigidbody;
    [SerializeField] private Animator _animator;
    [SerializeField] private SpriteRenderer _spriteRenderer;
    [SerializeField] private float _speed;
    [SerializeField] private float _jump;

    private bool _facingLeft;
    private bool _isGrounded;

    // ------------------------------------------------------------------------
    // Add a built-in UNITY METHOD that runs EVERY FRAME.
        // Detect input to move player left/right, jump, and kick
        // Change character facing with SpriteRenderer.flipX value
        // Set animation parameters 
    private void Update()
    {
        float horizontal = Input.GetAxisRaw("Horizontal");

        Vector2 velocity = _rigidbody.linearVelocity;
        velocity.x = horizontal * _speed;

        bool jumpPressed = Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow);
        if (jumpPressed && _isGrounded)
        {
            velocity.y = _jump;
            _isGrounded = false;
        }

        _rigidbody.linearVelocity = velocity;

        if (horizontal < 0.0f)
        {
            _facingLeft = true;
        }
        else if (horizontal > 0.0f)
        {
            _facingLeft = false;
        }

        _spriteRenderer.flipX = _facingLeft;

        if (Input.GetKeyDown(KeyCode.Space))
        {
            Kick();
        }

        _animator.SetBool("IsWalking", horizontal != 0.0f);
        _animator.SetBool("IsGrounded", _isGrounded);
    }

    // ------------------------------------------------------------------------
    private void Kick()
    {
        // Set animation parameter.
        _animator.SetTrigger("Kick");

        // Either activate left or right kick based on character facing
        if (_facingLeft)
        {
            _kickLeft.SetActive(true);
        }
        else
        {
            _kickRight.SetActive(true);
        }
    }

    // ------------------------------------------------------------------------
    // Use a built-in Unity method to detect COLLISION.
    // Use this to avoid allowing the Player to double jump- they should
    //      collide with an object with the Ground tag before being able to
    //      jump again.
    private void OnCollisionStay2D(Collision2D collision)
    {
        if (!collision.gameObject.CompareTag("Ground"))
            return;

        for (int i = 0; i < collision.contactCount; i++)
        {
            ContactPoint2D contact = collision.GetContact(i);
            if (contact.normal.y > 0.5f)
            {
                _isGrounded = true;
                return;
            }
        }
    }

    // ------------------------------------------------------------------------
    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            _isGrounded = false;
        }
    }
}
