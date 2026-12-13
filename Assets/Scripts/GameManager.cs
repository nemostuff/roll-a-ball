using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    // UI text to display elapsed gameplay time.
    public TextMeshProUGUI timerText;

    // UI button shown when the game ends (Win or Lose).
    public GameObject restartButton;

    // Audio source and sound clips for gameplay feedback.
    public AudioSource sfxSource;
    public AudioClip pickupSfx;
    public AudioClip jumpSfx;
    public AudioClip winSfx;
    public AudioClip loseSfx;

    private float elapsedTime;
    private bool isGameEnded;

    void Start()
    {
        if (sfxSource == null)
        {
            sfxSource = GetComponent<AudioSource>();
        }

        elapsedTime = 0f;
        isGameEnded = false;
        UpdateTimerText();

        if (restartButton != null)
        {
            restartButton.SetActive(false);
        }
    }

    void Update()
    {
        if (!isGameEnded)
        {
            elapsedTime += Time.deltaTime;
            UpdateTimerText();
        }

        // Allow restarting with the R key at any time (including after Player is destroyed).
        if (Keyboard.current != null && Keyboard.current.rKey.wasPressedThisFrame)
        {
            RestartGame();
        }
    }

    void UpdateTimerText()
    {
        if (timerText != null)
        {
            timerText.text = "Time: " + elapsedTime.ToString("F1") + "s";
        }
    }

    public void PlayPickupSfx()
    {
        if (sfxSource != null && pickupSfx != null)
        {
            sfxSource.PlayOneShot(pickupSfx);
        }
    }

    public void PlayJumpSfx()
    {
        if (sfxSource != null && jumpSfx != null)
        {
            sfxSource.PlayOneShot(jumpSfx);
        }
    }

    public void OnPlayerWin()
    {
        if (isGameEnded) return;
        isGameEnded = true;

        if (restartButton != null)
        {
            restartButton.SetActive(true);
        }

        if (sfxSource != null && winSfx != null)
        {
            sfxSource.PlayOneShot(winSfx);
        }
    }

    public void OnPlayerLose()
    {
        if (isGameEnded) return;
        isGameEnded = true;

        if (restartButton != null)
        {
            restartButton.SetActive(true);
        }

        if (sfxSource != null && loseSfx != null)
        {
            sfxSource.PlayOneShot(loseSfx);
        }
    }

    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
