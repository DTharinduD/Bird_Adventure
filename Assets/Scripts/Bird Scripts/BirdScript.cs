using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class BirdScript : MonoBehaviour
{
    [SerializeField] private float _moveSpeed = 5f;
    private Rigidbody2D _rBodey;
    private SpriteRenderer _sRenderer;
    private Animator _animator;
    private float _firstJumpForce = 5f, _secondJumpForce = 7f;
    private bool _isFirstJump, _isSecondJump;

    [SerializeField] private Text _healthText;
    [SerializeField] private Text _scoreText;

    [SerializeField]
    private int _playerHealth = 100;

    [SerializeField] private int _score = 0;

    [SerializeField] private bool _isGoingLeft;

    private void Awake()
    {
        _rBodey = GetComponent<Rigidbody2D>();
        _sRenderer = GetComponent<SpriteRenderer>();
        _animator = GetComponent<Animator>();

    }//Awake

    private void Start()
    {

    }//Start

    private void Update()
    {
        MoveBird();

        if (Input.GetKeyDown(KeyCode.Space))
        {
            JumpBird();
        }

        UpdateHealthText();
        UpdateScoreText();
    }//Update

    private void UpdateHealthText()
    {
        _healthText.text = "Health: " + _playerHealth.ToString();
    }//UpdateHealthText

    private void UpdateScoreText()
    {
        _scoreText.text = "Score: " + _score.ToString();
    }//UpdateScoreText

    private void MoveBird()
    {
        if (_isGoingLeft == true)//go left
        {
            _rBodey.velocity = new Vector2(-_moveSpeed, _rBodey.velocity.y);
        }
        else //go right
        {
            _rBodey.velocity = new Vector2(_moveSpeed, _rBodey.velocity.y);
        }
    }//MoveBird

    private void JumpBird()
    {

        if (_isFirstJump == true)
        {
            _isFirstJump = false;
            _rBodey.velocity = new Vector2(_rBodey.velocity.x, _firstJumpForce);
            _animator.SetTrigger("Fly");

        }
        else if (_isSecondJump == true)
        {

            _isSecondJump = false;
            _rBodey.velocity = new Vector2(_rBodey.velocity.x, _secondJumpForce);
            _animator.SetTrigger("Fly");

        }

    }//JumpBird

    private void OnCollisionEnter2D(Collision2D target)
    {
        if (target.collider.CompareTag("Border"))//if hit wall
        {
            _isGoingLeft = !_isGoingLeft;//change direction
            _sRenderer.flipX = _isGoingLeft; //flip sprite

        }

        if (target.collider.CompareTag("Ground"))//if hit ground
        {
            _isFirstJump = true;
            _isSecondJump = true;

        }
    }

    public void DealDamage(int _damageAmount)
    {
        _playerHealth -= _damageAmount;

        if (_playerHealth <= 0)
        {
            _playerHealth = 0;
            RestartLevel();
        }

    }

    public void IncreaseScore(int _scoreAmount)
    {
        _score += _scoreAmount;
    }

    private void RestartLevel()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }



}//class
