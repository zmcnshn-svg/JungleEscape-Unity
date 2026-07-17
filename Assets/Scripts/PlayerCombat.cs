using System.Collections;
using UnityEngine;

public class PlayerCombat : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private ClubManager clubManager;
    [SerializeField] private PlayerMovement playerMovement;
    [SerializeField] private Transform clubPivot;
    [SerializeField] private GameObject clubSwingEffect;
    
    [Header("Audio")]
	[SerializeField] private AudioSource audioSource;
	[SerializeField] private AudioClip attackSound;

    [Header("Attack Settings")]
    [SerializeField] private Transform attackPoint;
    [SerializeField] private float attackPointDistance = 0.65f;
    [SerializeField] private float attackRange = 0.7f;
    [SerializeField] private float attackDuration = 0.12f;
    [SerializeField] private float attackCooldown = 1f;

    [Header("Default Attack Motion")]
    [SerializeField] private Vector3 idlePosition =
        new Vector3(0.18f, -0.05f, 0f);

    [SerializeField] private Vector3 windUpPosition =
        new Vector3(0.05f, 0.08f, 0f);

    [SerializeField] private Vector3 hitPosition =
        new Vector3(0.45f, -0.02f, 0f);

    [SerializeField] private float idleRotationZ = 55f;
    [SerializeField] private float windUpRotationZ = 95f;
    [SerializeField] private float hitRotationZ = -45f;

    [Header("Left Attack Rotation")]
    [SerializeField] private float leftIdleRotationZ = 125f;
    [SerializeField] private float leftWindUpRotationZ = 225f;
    [SerializeField] private float leftHitRotationZ = 85f;

    private bool _isAttacking;
    private float _lastAttackTime;

    private Vector3 _directionalIdlePosition;
    private Vector3 _directionalWindUpPosition;
    private Vector3 _directionalHitPosition;

    private float _directionalIdleRotationZ;
    private float _directionalWindUpRotationZ;
    private float _directionalHitRotationZ;

    public void Attack()
    {
        if (_isAttacking)
        {
            return;
        }

        if (Time.time < _lastAttackTime + attackCooldown)
        {
            return;
        }

        if (clubManager == null)
        {
            Debug.LogWarning("ClubManager is missing!");
            return;
        }

        if (!clubManager.HasClub)
        {
            Debug.Log("You need a wooden club first!");
            return;
        }

        if (playerMovement == null)
        {
            Debug.LogWarning("PlayerMovement is missing!");
            return;
        }

        _lastAttackTime = Time.time;

        UpdateAttackDirection();

        Debug.Log("Player attacked! Damage: " + clubManager.Damage);
		
		if (audioSource != null && attackSound != null)
		{
   			audioSource.PlayOneShot(attackSound);
		}
		
		DealDamageToEnemies();
		StartCoroutine(PlayAttackAnimation());
	}

    private void UpdateAttackDirection()
    {
        Vector2 direction = playerMovement.LastMoveDirection;

        bool isHorizontal =
            Mathf.Abs(direction.x) > Mathf.Abs(direction.y);

        bool isFacingLeft =
            isHorizontal && direction.x < 0f;

        float directionAngle = GetDirectionAngle(direction);

        Vector2 attackDirection =
            Quaternion.Euler(0f, 0f, directionAngle) * Vector2.right;

        if (attackPoint != null)
        {
            attackPoint.localPosition =
                attackDirection * attackPointDistance;
        }

        _directionalIdlePosition =
            RotatePosition(idlePosition, directionAngle);

        _directionalWindUpPosition =
            RotatePosition(windUpPosition, directionAngle);

        _directionalHitPosition =
            RotatePosition(hitPosition, directionAngle);

        if (isFacingLeft)
        {
            _directionalIdleRotationZ = leftIdleRotationZ;
            _directionalWindUpRotationZ = leftWindUpRotationZ;
            _directionalHitRotationZ = leftHitRotationZ;
        }
        else
        {
            _directionalIdleRotationZ =
                idleRotationZ + directionAngle;

            _directionalWindUpRotationZ =
                windUpRotationZ + directionAngle;

            _directionalHitRotationZ =
                hitRotationZ + directionAngle;
        }
    }

    private float GetDirectionAngle(Vector2 direction)
    {
        if (Mathf.Abs(direction.x) > Mathf.Abs(direction.y))
        {
            return direction.x > 0f ? 0f : 180f;
        }

        return direction.y > 0f ? 90f : -90f;
    }

    private Vector3 RotatePosition(Vector3 position, float angle)
    {
        return Quaternion.Euler(0f, 0f, angle) * position;
    }

    private void DealDamageToEnemies()
    {
        if (attackPoint == null)
        {
            Debug.LogWarning("AttackPoint is missing!");
            return;
        }

        Collider2D[] hitColliders = Physics2D.OverlapCircleAll(
            attackPoint.position,
            attackRange
        );

        foreach (Collider2D hitCollider in hitColliders)
        {
            EnemyHealth enemyHealth =
                hitCollider.GetComponent<EnemyHealth>();

            if (enemyHealth == null)
            {
                continue;
            }

            enemyHealth.TakeDamage(clubManager.Damage);
        }
    }

    private IEnumerator PlayAttackAnimation()
    {
        _isAttacking = true;

        if (clubPivot == null)
        {
            Debug.LogWarning("ClubPivot is missing!");
            _isAttacking = false;
            yield break;
        }

        if (clubSwingEffect != null)
        {
            clubSwingEffect.SetActive(false);
        }

        Quaternion idleRotation = Quaternion.Euler(
            0f,
            0f,
            _directionalIdleRotationZ
        );

        Quaternion windUpRotation = Quaternion.Euler(
            0f,
            0f,
            _directionalWindUpRotationZ
        );

        Quaternion hitRotation = Quaternion.Euler(
            0f,
            0f,
            _directionalHitRotationZ
        );

        float windUpTime = attackDuration * 0.45f;
        float hitTime = attackDuration * 0.35f;
        float returnTime = attackDuration * 0.7f;

        float timer = 0f;

        while (timer < windUpTime)
        {
            timer += Time.deltaTime;

            float t = timer / windUpTime;
            float smoothT = Mathf.SmoothStep(0f, 1f, t);

            clubPivot.localPosition = Vector3.Lerp(
                _directionalIdlePosition,
                _directionalWindUpPosition,
                smoothT
            );

            clubPivot.localRotation = Quaternion.Lerp(
                idleRotation,
                windUpRotation,
                smoothT
            );

            yield return null;
        }

        if (clubSwingEffect != null)
        {
            clubSwingEffect.SetActive(true);
        }

        timer = 0f;

        while (timer < hitTime)
        {
            timer += Time.deltaTime;

            float t = timer / hitTime;
            float smoothT = Mathf.SmoothStep(0f, 1f, t);

            clubPivot.localPosition = Vector3.Lerp(
                _directionalWindUpPosition,
                _directionalHitPosition,
                smoothT
            );

            clubPivot.localRotation = Quaternion.Lerp(
                windUpRotation,
                hitRotation,
                smoothT
            );

            yield return null;
        }

        yield return new WaitForSeconds(0.06f);

        if (clubSwingEffect != null)
        {
            clubSwingEffect.SetActive(false);
        }

        timer = 0f;

        while (timer < returnTime)
        {
            timer += Time.deltaTime;

            float t = timer / returnTime;
            float smoothT = Mathf.SmoothStep(0f, 1f, t);

            clubPivot.localPosition = Vector3.Lerp(
                _directionalHitPosition,
                _directionalIdlePosition,
                smoothT
            );

            clubPivot.localRotation = Quaternion.Lerp(
                hitRotation,
                idleRotation,
                smoothT
            );

            yield return null;
        }

        clubPivot.localPosition = _directionalIdlePosition;
        clubPivot.localRotation = idleRotation;

        _isAttacking = false;
    }

    private void OnDrawGizmosSelected()
    {
        if (attackPoint == null)
        {
            return;
        }

        Gizmos.DrawWireSphere(
            attackPoint.position,
            attackRange
        );
    }
}