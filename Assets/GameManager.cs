using System;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("Player & Progression")]
    public int lives = 3;
    public int crystals = 0;
    public int questStage = 0; // 0..5 across the 5-step exploration quest chain
    public float timeRemaining = 240f; // 4:00 countdown timer
    public Vector3 respawnPoint;
    public Transform player;

    [Header("HUD Elements")]
    public Text livesText;
    public Text crystalText;
    public Text timerText;
    public Text missionText;
    public Text interactPrompt;

    [Header("Feedback & Alerts")]
    public Image damageVignette;
    public GameObject lifeAlertBanner;
    public Text lifeAlertText;
    public GameObject checkpointToast;
    public Text checkpointToastText;

    [Header("Screens & Modals")]
    public GameObject questionPanel;
    public Text questionText;
    public Text hintText;
    public Button[] optionButtons;
    public GameObject gameOverPanel;
    public Text gameOverText;
    public GameObject victoryPanel;
    public GameObject pausePanel;
    public GameObject mainMenuPanel;

    private int correctOptionIndex;
    private GameObject objectToUnlock;
    private string pendingMissionUpdate;
    private Action pendingOnCorrect;

    private bool isPaused = false;
    private bool isGameEnded = false;
    private float invulnerableUntil = 0f;
    private float vignetteAlpha = 0f;
    private float lifeBannerTimer = 0f;
    private float checkpointToastTimer = 0f;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        if (player != null) respawnPoint = player.position;
        if (damageVignette != null)
        {
            Color c = damageVignette.color;
            c.a = 0f;
            damageVignette.color = c;
        }
        if (lifeAlertBanner != null) lifeAlertBanner.SetActive(false);
        if (checkpointToast != null) checkpointToast.SetActive(false);

        UpdateHUD();
        UpdateTimerDisplay();
        Time.timeScale = 0f;
        if (mainMenuPanel != null) mainMenuPanel.SetActive(true);
    }

    void Update()
    {
        // Escape pauses only during active gameplay
        if (Input.GetKeyDown(KeyCode.Escape) && !isGameEnded)
        {
            bool menuOpen = mainMenuPanel != null && mainMenuPanel.activeSelf;
            bool qOpen = questionPanel != null && questionPanel.activeSelf;
            if (!menuOpen && !qOpen)
                TogglePause();
        }

        // Smoothly fade red damage vignette (even across pause transitions via unscaledDeltaTime)
        if (damageVignette != null && vignetteAlpha > 0f)
        {
            vignetteAlpha = Mathf.Max(0f, vignetteAlpha - Time.unscaledDeltaTime * 0.9f);
            Color c = damageVignette.color;
            c.a = vignetteAlpha;
            damageVignette.color = c;
        }

        // Animated "-1 LIFE!" center-top banner countdown
        if (lifeAlertBanner != null && lifeBannerTimer > 0f)
        {
            lifeBannerTimer -= Time.unscaledDeltaTime;
            float pulse = 1f + Mathf.Sin(Time.unscaledTime * 14f) * 0.045f;
            lifeAlertBanner.transform.localScale = Vector3.one * pulse;
            if (lifeBannerTimer <= 0f)
            {
                lifeAlertBanner.transform.localScale = Vector3.one;
                lifeAlertBanner.SetActive(false);
            }
        }

        // Checkpoint saved toast countdown
        if (checkpointToast != null && checkpointToastTimer > 0f)
        {
            checkpointToastTimer -= Time.unscaledDeltaTime;
            if (checkpointToastTimer <= 0f)
                checkpointToast.SetActive(false);
        }

        // 4:00 Countdown Timer (pauses automatically when Time.timeScale == 0)
        if (!isGameEnded && Time.timeScale > 0f)
        {
            timeRemaining = Mathf.Max(0f, timeRemaining - Time.deltaTime);
            UpdateTimerDisplay();
            if (timeRemaining <= 0f)
            {
                TriggerGameOver("GAME OVER - Time Ran Out!");
            }
        }
    }

    public void StartGame()
    {
        if (mainMenuPanel != null) mainMenuPanel.SetActive(false);
        Time.timeScale = 1f;
    }

    public void TogglePause()
    {
        if (isGameEnded) return;
        isPaused = !isPaused;
        if (pausePanel != null) pausePanel.SetActive(isPaused);
        Time.timeScale = isPaused ? 0f : 1f;
    }

    public void ShowInteractPrompt(bool show, string msg = "Press E to Interact")
    {
        if (interactPrompt != null)
        {
            interactPrompt.gameObject.SetActive(show);
            interactPrompt.text = msg;
        }
    }

    public void SetCheckpoint(Vector3 newRespawnPoint, string checkpointName)
    {
        respawnPoint = newRespawnPoint;
        if (checkpointToast != null && checkpointToastText != null)
        {
            checkpointToastText.text = "Checkpoint Saved: " + checkpointName;
            checkpointToast.SetActive(true);
            checkpointToastTimer = 2.4f;
        }
    }

    public void OpenQuestion(string q, string[] options, int correctIdx, string hint, GameObject unlockTarget)
    {
        OpenQuestion(q, options, correctIdx, hint, unlockTarget, "Mission: Continue exploring the jungle!", null);
    }

    public void OpenQuestion(
        string q,
        string[] options,
        int correctIdx,
        string hint,
        GameObject unlockTarget,
        string nextMissionText,
        Action onCorrectCallback)
    {
        questionPanel.SetActive(true);
        questionText.text = q;
        hintText.text = "";
        correctOptionIndex = correctIdx;
        objectToUnlock = unlockTarget;
        pendingMissionUpdate = nextMissionText;
        pendingOnCorrect = onCorrectCallback;
        Time.timeScale = 0f;

        for (int i = 0; i < optionButtons.Length; i++)
        {
            if (i < options.Length)
            {
                optionButtons[i].gameObject.SetActive(true);
                Text btnText = optionButtons[i].GetComponentInChildren<Text>();
                if (btnText != null) btnText.text = options[i];
                int idx = i;
                optionButtons[i].onClick.RemoveAllListeners();
                optionButtons[i].onClick.AddListener(() => CheckAnswer(idx, hint));
            }
            else
            {
                optionButtons[i].gameObject.SetActive(false);
            }
        }
    }

    void CheckAnswer(int chosenIdx, string hint)
    {
        if (chosenIdx == correctOptionIndex)
        {
            questionPanel.SetActive(false);
            Time.timeScale = 1f;
            if (objectToUnlock != null) objectToUnlock.SetActive(true);
            if (missionText != null && !string.IsNullOrEmpty(pendingMissionUpdate))
                missionText.text = pendingMissionUpdate;

            Action cb = pendingOnCorrect;
            pendingOnCorrect = null;
            cb?.Invoke();
        }
        else
        {
            hintText.text = "Wrong! Hint: " + hint + " (Try again - No life lost)";
        }
    }

    public void CollectCrystal()
    {
        if (isGameEnded) return;
        crystals++;
        UpdateHUD();
        if (missionText != null) missionText.text = "Crystal Piece 1 Collected! Level 1 Complete!";
        isGameEnded = true;
        if (victoryPanel != null)
        {
            victoryPanel.SetActive(true);
            Time.timeScale = 0f;
        }
    }

    public void LoseLife()
    {
        if (isGameEnded || Time.unscaledTime < invulnerableUntil) return;
        invulnerableUntil = Time.unscaledTime + 1.8f;

        lives = Mathf.Max(0, lives - 1);
        UpdateHUD();

        // Red screen vignette flash
        vignetteAlpha = 0.55f;
        if (damageVignette != null)
        {
            Color c = damageVignette.color;
            c.a = vignetteAlpha;
            damageVignette.color = c;
        }

        if (lives <= 0)
        {
            TriggerGameOver("GAME OVER - Out of Lives!");
            return;
        }

        // Bold animated "-1 LIFE!" alert banner for 2.5s
        if (lifeAlertBanner != null && lifeAlertText != null)
        {
            lifeAlertText.text = "-1 LIFE! Watch out for hazards! Lives Left: " + lives;
            lifeAlertBanner.SetActive(true);
            lifeBannerTimer = 2.5f;
        }

        // Respawn Alex at active checkpoint
        if (player != null)
        {
            CharacterController cc = player.GetComponent<CharacterController>();
            if (cc != null) cc.enabled = false;
            player.position = respawnPoint;
            if (cc != null) cc.enabled = true;
        }
    }

    private void TriggerGameOver(string message)
    {
        isGameEnded = true;
        if (lifeAlertBanner != null) lifeAlertBanner.SetActive(false);
        if (questionPanel != null) questionPanel.SetActive(false);
        if (pausePanel != null) pausePanel.SetActive(false);
        if (gameOverText != null) gameOverText.text = message;
        if (gameOverPanel != null) gameOverPanel.SetActive(true);
        Time.timeScale = 0f;
    }

    void UpdateHUD()
    {
        if (livesText != null) livesText.text = "Lives: " + lives;
        if (crystalText != null) crystalText.text = "Crystals: " + crystals + " / 2";
    }

    void UpdateTimerDisplay()
    {
        if (timerText == null) return;
        int totalSec = Mathf.CeilToInt(timeRemaining);
        int mins = totalSec / 60;
        int secs = totalSec % 60;
        timerText.text = string.Format("Time Left: {0:00}:{1:00}", mins, secs);
        timerText.color = (timeRemaining <= 30f) ? new Color(1f, 0.35f, 0.25f) : Color.white;
    }

    public void RetryLevel()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
