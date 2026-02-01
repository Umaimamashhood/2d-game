using System;
using UnityEngine;

public class enemy : MonoBehaviour
{
    [SerializeField] private float _speed = 2f;
    [SerializeField] private GameObject _crabDead;
    
    public event Action OnDie= null;
    private Rigidbody2D _rb2d;
    private Transform _playerTransform;
    public bool stopped = false;

    void Start()
    {
        _rb2d = GetComponent<Rigidbody2D>();
        _rb2d.gravityScale = 0f;  // 2D enemy shouldn't fall

        // Find player by tag (safe method)
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            _playerTransform = playerObj.transform;
        }
        else
        {
            Debug.LogWarning("Player not found! Enemy will stop.");
            stopped = true;
        }
    }

    void FixedUpdate()
    {
        Move();
    }

    private void Move()
    {
        if (stopped || _playerTransform == null)
        {
            _rb2d.velocity = Vector2.zero;
            return;
        }

        Vector2 directionToPlayer = (_playerTransform.position - transform.position);
        directionToPlayer.Normalize();
        _rb2d.velocity = directionToPlayer * _speed;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Weapon"))
        {
            Instantiate(_crabDead, transform.position, Quaternion.identity);
            Destroy(gameObject);
            if(OnDie != null)
            {
                OnDie();
            }
        }
    }
}
