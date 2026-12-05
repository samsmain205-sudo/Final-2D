using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    [SerializeField] private GameObject _kickLeft;
    [SerializeField] private GameObject _kickRight;
    [SerializeField] private GameController _gameController;
    [SerializeField] private Animator _animator;
    [SerializeField] private SpriteRenderer _spriteRenderer;
    [SerializeField] private Rigidbody2D _rigidbody;


    // Add member variables to store references to this GameObject's 
    //      Rigidbody, Animator, and SpriteRenderer.
    [SerializeField] private float _speed;
    [SerializeField] private float _jump;

    private bool _facingLeft;
    private bool _isGrounded = true;
    private bool _jumpInputWasPressed;
    private float _attackTime;


    private void Update(){
         
        // Detect for left and right keys 
         _rigidbody.linearVelocity = new Vector2(
            Input.GetAxis("Horizontal") * _speed,
            _rigidbody.linearVelocity.y
        );

        // Detect a new jump press so holding the key cannot jump again on landing.
        float verticalInput = Input.GetAxisRaw("Vertical");
        bool jumpPressed = verticalInput > 0 && !_jumpInputWasPressed;
        _jumpInputWasPressed = verticalInput > 0;
        if (jumpPressed && _isGrounded)
        {
            _rigidbody.linearVelocity = new Vector2(
                _rigidbody.linearVelocity.x,
                _jump
            );
            _isGrounded = false;
        }
        
        // Change character facing 
        if (Input.GetAxis("Horizontal") < 0 && !_facingLeft)
        {
            _spriteRenderer.flipX = true;
            _facingLeft = true;
        }
        else if (Input.GetAxis("Horizontal") > 0 && _facingLeft)
        {
            _spriteRenderer.flipX = false;
            _facingLeft = false;
        }

        if (Input.GetKeyDown(KeyCode.Space))
        {
            Kick();
        }

        // Set animation state params
        _animator.SetBool("walking", _rigidbody.linearVelocity.x != 0.0f);
        _animator.SetBool("jump", _rigidbody.linearVelocity.y != 0.0f);

    }

    // ------------------------------------------------------------------------
    // Add a built-in UNITY METHOD that runs EVERY FRAME.
        // Detect input to move player left/right, jump, and kick
        // Change character facing with SpriteRenderer.flipX value
        // Set animation parameters 

    // ------------------------------------------------------------------------
    private void Kick()
    {
         {
        if (_facingLeft)
        {
            _kickLeft.SetActive(true);
        }
        else
        {
            _kickRight.SetActive(true);
        }

        _animator.Play("kicking");
        }


        // Set animation parameter.

        // Either activate left or right kick based on character facing
    }

    // ------------------------------------------------------------------------
    // Use a built-in Unity method to detect COLLISION.
    // Use this to avoid allowing the Player to double jump- they should
    //      collide with an object with the Ground tag before being able to
    //      jump again.

    private void OnCollisionEnter2D(Collision2D collision)
    {
        string tag = collision.gameObject.tag;
        if ((tag.Equals("Ground") || tag.Equals("Platform")) &&
            collision.GetContact(0).normal.y > 0.5f)
        {
            _isGrounded = true;
        }
    }
}
