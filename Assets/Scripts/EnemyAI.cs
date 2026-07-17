using UnityEngine;

public class EnemyAI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform player;
    [SerializeField] private Animator enemyAnimator;

    [Header("Movement Settings")]
    [SerializeField] private float moveSpeed = 0.5f;
    [SerializeField] private float detectionRange = 4f;
    [SerializeField] private float attackRange = 0.8f;

    [Header("Obstacle Avoidance")]
    [SerializeField] private LayerMask obstacleLayer;
    [SerializeField] private float obstacleCheckDistance = 0.7f;
    [SerializeField] private float avoidStrength = 1f;

    [Header("Attack Settings")]
    [SerializeField] private int damage = 1;
    [SerializeField] private float attackCooldown = 1f;

    [Header("Audio")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip playerHitSound;
    [SerializeField] private float playerHitVolume = 0.7f;

    private Rigidbody2D _rigidbody;
    private float _lastAttackTime;
    private Vector2 _moveDirection;

    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody2D>();

        if (player == null)
        {
            GameObject playerObject =
                GameObject.FindGameObjectWithTag("Player");

            if (playerObject != null)
            {
                player = playerObject.transform;
            }
        }
    }

    private void Update()
    {
        if (player == null)
        {
            Idle();
            return;
        }

        float distanceToPlayer = Vector2.Distance(
            transform.position,
            player.position
        );

        if (distanceToPlayer > detectionRange)
        {
            Idle();
            return;
        }

        if (distanceToPlayer > attackRange)
        {
            PrepareChasePlayer();
            return;
        }

        AttackPlayer();
    }

    private void FixedUpdate()
    {
        if (_moveDirection == Vector2.zero)
        {
            return;
        }

        Vector2 newPosition =
            _rigidbody.position +
            _moveDirection * moveSpeed * Time.fixedDeltaTime;

        _rigidbody.MovePosition(newPosition);
    }

    private void Idle()
    {
        _moveDirection = Vector2.zero;

        if (enemyAnimator != null)
        {
            enemyAnimator.SetBool("IsMoving", false);
        }
    }

    private void PrepareChasePlayer()
    {
        Vector2 directionToPlayer =
            ((Vector2)player.position - _rigidbody.position).normalized;

        RaycastHit2D obstacleHit = Physics2D.Raycast(
            _rigidbody.position,
            directionToPlayer,
            obstacleCheckDistance,
            obstacleLayer
        );

        if (obstacleHit.collider != null)
        {
            Vector2 sideDirection =
                Vector2.Perpendicular(directionToPlayer).normalized;

            Vector2 rightDirection =
                (directionToPlayer + sideDirection * avoidStrength).normalized;

            Vector2 leftDirection =
                (directionToPlayer - sideDirection * avoidStrength).normalized;

            bool rightBlocked = Physics2D.Raycast(
                _rigidbody.position,
                rightDirection,
                obstacleCheckDistance,
                obstacleLayer
            );

            bool leftBlocked = Physics2D.Raycast(
                _rigidbody.position,
                leftDirection,
                obstacleCheckDistance,
                obstacleLayer
            );

            if (!rightBlocked)
            {
                _moveDirection = rightDirection;
            }
            else if (!leftBlocked)
            {
                _moveDirection = leftDirection;
            }
            else
            {
                _moveDirection = Vector2.zero;
            }
        }
        else
        {
            _moveDirection = directionToPlayer;
        }

        if (enemyAnimator != null)
        {
            enemyAnimator.SetBool(
                "IsMoving",
                _moveDirection != Vector2.zero
            );
        }
    }

    private void AttackPlayer()
    {
        _moveDirection = Vector2.zero;

        if (enemyAnimator != null)
        {
            enemyAnimator.SetBool("IsMoving", false);
        }

        if (Time.time < _lastAttackTime + attackCooldown)
        {
            return;
        }

        _lastAttackTime = Time.time;

        Debug.Log("Enemy attacked!");

        if (enemyAnimator != null)
        {
            enemyAnimator.SetTrigger("Attack");
        }

        PlayerHealth playerHealth =
            player.GetComponent<PlayerHealth>();

        if (playerHealth == null)
        {
            return;
        }

        playerHealth.TakeDamage(damage);

        if (audioSource != null && playerHitSound != null)
        {
            audioSource.PlayOneShot(
                playerHitSound,
                playerHitVolume
            );
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.DrawWireSphere(
            transform.position,
            detectionRange
        );

        Gizmos.DrawWireSphere(
            transform.position,
            attackRange
        );

        Gizmos.color = Color.yellow;

        Gizmos.DrawLine(
            transform.position,
            transform.position +
            (Vector3)_moveDirection * obstacleCheckDistance
        );
    }
}