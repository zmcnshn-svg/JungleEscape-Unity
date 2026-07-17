using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    [SerializeField] private int maxHealth = 8;
    [SerializeField] private RectTransform healthBarFill;

    private int _currentHealth;
    private bool _isDead;
    private float _initialHealthBarWidth;

    private void Awake()
    {
        _currentHealth = maxHealth;
        _isDead = false;

        if (healthBarFill != null)
        {
            _initialHealthBarWidth = healthBarFill.sizeDelta.x;
        }

        UpdateHealthBar();
    }

    public void TakeDamage(int damage)
    {
        if (_isDead)
        {
            return;
        }

        _currentHealth -= damage;

        if (_currentHealth < 0)
        {
            _currentHealth = 0;
        }

        Debug.Log("Player took damage! Current Health: " + _currentHealth);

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

        healthBarFill.sizeDelta = new Vector2(
            _initialHealthBarWidth * healthPercent,
            healthBarFill.sizeDelta.y
        );
    }

    private void Die()
    {
        _isDead = true;

        Debug.Log("Player died!");

        GameManager gameManager = FindFirstObjectByType<GameManager>();

        if (gameManager != null)
        {
            gameManager.GameOver();
        }

        gameObject.SetActive(false);
    }
}