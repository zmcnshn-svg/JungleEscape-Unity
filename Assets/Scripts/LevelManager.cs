using UnityEngine;

public class LevelManager : MonoBehaviour
{
    [Header("Portal")]
    [SerializeField] private GameObject exitPortal;

    [Header("Audio")]
    [SerializeField] private AudioClip portalOpenSound;
    [SerializeField] private float portalOpenVolume = 0.7f;

    private int _remainingEnemies;
    private bool _isPortalOpened;

    private void Awake()
    {
        _isPortalOpened = false;

        if (exitPortal != null)
        {
            exitPortal.SetActive(false);
        }
    }

    public void SetRemainingEnemies(int enemyCount)
    {
        _remainingEnemies = enemyCount;

        Debug.Log("Remaining Enemies: " + _remainingEnemies);
    }

    public void EnemyDied()
    {
        if (_remainingEnemies <= 0)
        {
            return;
        }

        _remainingEnemies--;

        Debug.Log(
            "Enemy died. Remaining Enemies: " +
            _remainingEnemies
        );

        if (_remainingEnemies <= 0)
        {
            OpenPortal();
        }
    }

    private void OpenPortal()
    {
        if (_isPortalOpened)
        {
            return;
        }

        _isPortalOpened = true;

        Debug.Log("Portal opened!");

        if (exitPortal != null)
        {
            exitPortal.SetActive(true);
        }

        if (portalOpenSound != null)
        {
            Vector3 soundPosition = transform.position;

            if (exitPortal != null)
            {
                soundPosition = exitPortal.transform.position;
            }

            AudioSource.PlayClipAtPoint(
                portalOpenSound,
                soundPosition,
                portalOpenVolume
            );
        }
    }
}