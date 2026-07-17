using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [Header("Panels")]
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private GameObject levelCompletePanel;

    [Header("Audio")]
    [SerializeField] private AudioClip victorySound;
    [SerializeField] private float victoryVolume = 0.7f;

    private bool _isGameOver;
    private bool _isLevelComplete;

    private void Awake()
    {
        _isGameOver = false;
        _isLevelComplete = false;

        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(false);
        }

        if (levelCompletePanel != null)
        {
            levelCompletePanel.SetActive(false);
        }

        Time.timeScale = 1f;
    }

    public void GameOver()
    {
        if (_isGameOver || _isLevelComplete)
        {
            return;
        }

        _isGameOver = true;

        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
        }

        Time.timeScale = 0f;
    }

    public void LevelComplete()
    {
        if (_isGameOver || _isLevelComplete)
        {
            return;
        }

        _isLevelComplete = true;

        if (levelCompletePanel != null)
        {
            levelCompletePanel.SetActive(true);
        }

        if (victorySound != null)
        {
            AudioSource.PlayClipAtPoint(
                victorySound,
                Vector3.zero,
                victoryVolume
            );
        }

        Time.timeScale = 0f;
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().buildIndex
        );
    }

    public void ExitGame()
    {
        Time.timeScale = 1f;

        Debug.Log("Exit Game!");

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}