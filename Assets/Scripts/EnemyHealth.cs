using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    [SerializeField] private int maxHealth = 4;
    [SerializeField] private Transform healthBarFill;

    [Header("Audio")]
    [SerializeField] private AudioClip deathSound;
    [SerializeField] private float deathVolume = 0.7f;

    private int _currentHealth;
    private Vector3 _initialHealthBarScale;

    private void Awake()
    {
        _currentHealth = maxHealth;

        if (healthBarFill != null)
        {
            _initialHealthBarScale = healthBarFill.localScale;
        }
    }

    public void TakeDamage(int damage)
    {
        _currentHealth -= damage;

        if (_currentHealth < 0)
        {
            _currentHealth = 0;
        }

        Debug.Log("Enemy took damage! Current Health: " + _currentHealth);

        UpdateHealthBar();

        if (_currentHealth <= 0)
        {
            Die();
        }
    }

    private void UpdateHealthBar()
    {
        if (healthBarFill == null)
        {
            return;
        }

        float healthPercent = (float)_currentHealth / maxHealth;
        float newScaleX = _initialHealthBarScale.x * healthPercent;

        healthBarFill.localScale = new Vector3(
            newScaleX,
            _initialHealthBarScale.y,
            _initialHealthBarScale.z
        );

        float lostScaleX =
            _initialHealthBarScale.x - newScaleX;

        healthBarFill.localPosition = new Vector3(
            -lostScaleX / 2f,
            healthBarFill.localPosition.y,
            healthBarFill.localPosition.z
        );
    }

    private void Die()
    {
        Debug.Log("Enemy died!");

        if (deathSound != null)
        {
            AudioSource.PlayClipAtPoint(
                deathSound,
                transform.position,
                deathVolume
            );
        }

        LevelManager levelManager =
            FindFirstObjectByType<LevelManager>();

        if (levelManager != null)
        {
            levelManager.EnemyDied();
        }

        Destroy(gameObject);
    }
}