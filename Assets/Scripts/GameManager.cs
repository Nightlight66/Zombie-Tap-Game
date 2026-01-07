using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    [SerializeField] private List<Mole> moles;

    [Header("UI objects")]
    [SerializeField] private GameObject gameUI;
    [SerializeField] private TextMeshProUGUI timeText;
    [SerializeField] private TextMeshProUGUI scoreText;

    [Header("Game Over UI")]
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private GameObject restartButton;
    [SerializeField] private GameObject menuButton;

    [Header("Bomb Over UI")]
    [SerializeField] private GameObject bombOverPanel;
    [SerializeField] private GameObject rrestartButton;
    [SerializeField] private GameObject mmenuButton;

    [Header("Pause UI")]
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private GameObject resumeButton;
    [SerializeField] private GameObject rrrestartButton;
    [SerializeField] private GameObject mmmenuButton;

    public float startingTime = 120f;

    private float timeRemaining;
    private HashSet<Mole> currentMoles = new HashSet<Mole>();
    private int score;
    private bool playing = false;
    private bool isPaused = false;

    void Start() {
        Time.timeScale = 1f; // Pastikan waktu berjalan normal saat game dimulai
        StartGame();
    }
    public bool IsPaused() {
    return isPaused;
}
    public bool IsGameOver() {
    return !playing;
}

    public void StartGame() {
        gameUI.SetActive(true);
        gameOverPanel.SetActive(false);
        bombOverPanel.SetActive(false);
        pausePanel.SetActive(false);

        // Reset dan sembunyikan mole
        for (int i = 0; i < moles.Count; i++) {
            moles[i].Hide();
            moles[i].SetIndex(i);
        }

        currentMoles.Clear();
        timeRemaining = startingTime;
        score = 0;
        scoreText.text = "0";
        playing = true;
    }

    public void GameOver(int type) {
        if (type == 0) {
            gameOverPanel.SetActive(true);
        } else {
            bombOverPanel.SetActive(true);
        }

        foreach (Mole mole in moles) {
            mole.StopGame();
        }

        playing = false;
        
    }

    public void RestartGame() {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void GoToMenu() {
        Time.timeScale = 1f; // Reset time scale saat kembali ke menu
        SceneManager.LoadScene("menu");
    }

    public void PauseGame() {
        isPaused = true;
        Time.timeScale = 0f;
        pausePanel.SetActive(true);
    }

    public void ResumeGame() {
        pausePanel.SetActive(false);
        Time.timeScale = 1f;
        isPaused = false;
    }

    void Update() {
        if (playing && !isPaused) {
            timeRemaining -= Time.deltaTime;
            if (timeRemaining <= 0) {
                timeRemaining = 0;
                GameOver(0);
            }

            timeText.text = $"{(int)timeRemaining / 60}:{(int)timeRemaining % 60:D2}";

            if (currentMoles.Count <= (score / 10)) {
                int index = Random.Range(0, moles.Count);
                if (!currentMoles.Contains(moles[index])) {
                    currentMoles.Add(moles[index]);
                    moles[index].Activate(score / 10);
                }
            }
        }

        if (Input.GetKeyDown(KeyCode.Escape) && playing) {
            if (isPaused) {
                ResumeGame();
            } else {
                PauseGame();
            }
        }
    }

    public void AddScore(int moleIndex) {
        score += 1;
        scoreText.text = $"{score}";
        currentMoles.Remove(moles[moleIndex]);
    }

    public void Missed(int moleIndex, bool isMole) {
        if (isMole) {
            timeRemaining -= 1;
        }
        currentMoles.Remove(moles[moleIndex]);
    }

    public void PenaltyScore(int moleIndex) {
        score = Mathf.Max(0, score - 5);
        scoreText.text = $"{score}";
        currentMoles.Remove(moles[moleIndex]);
    }
}
