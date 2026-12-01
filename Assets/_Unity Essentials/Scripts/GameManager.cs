using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("Paramètres de la partie")]
    public float gameDuration = 60f;
    private float timeRemaining;
    public int currentScore = 0;
    private bool isGamePlaying = false;

    [Header("Groupes d'emplacements des fromages")]
    public GameObject easyCheesesGroup;
    public GameObject mediumCheesesGroup;
    public GameObject hardCheesesGroup;

    // 0 = Facile, 1 = Moyen, 2 = Difficile
    private int currentDifficulty = 0;
    private string[] difficultyNames = { "Easy", "Normal", "Hard" };

    [Header("Interface (UI)")]
    public GameObject startPanel;
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI timerText;
    public GameObject gameOverPanel;
    public TextMeshProUGUI leaderboardText;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        // Met le jeu en attente sur l'écran d'accueil
        isGamePlaying = false;
        Time.timeScale = 0f;

        if (startPanel != null) startPanel.SetActive(true);
        if (gameOverPanel != null) gameOverPanel.SetActive(false);

        // Désactive tous les groupes en attendant le choix du joueur
        if (easyCheesesGroup != null) easyCheesesGroup.SetActive(false);
        if (mediumCheesesGroup != null) mediumCheesesGroup.SetActive(false);
        if (hardCheesesGroup != null) hardCheesesGroup.SetActive(false);
    }

    // Appelé par les 3 boutons de l'écran d'accueil (0 = Facile, 1 = Moyen, 2 = Difficile)
    public void StartGame(int difficultyIndex)
    {
        currentDifficulty = difficultyIndex;
        currentScore = 0;
        timeRemaining = gameDuration;

        // Active uniquement l'emplacement des fromages de la difficulté choisie
        if (easyCheesesGroup != null) easyCheesesGroup.SetActive(difficultyIndex == 0);
        if (mediumCheesesGroup != null) mediumCheesesGroup.SetActive(difficultyIndex == 1);
        if (hardCheesesGroup != null) hardCheesesGroup.SetActive(difficultyIndex == 2);

        if (startPanel != null) startPanel.SetActive(false);
        if (gameOverPanel != null) gameOverPanel.SetActive(false);

        isGamePlaying = true;
        Time.timeScale = 1f;
        UpdateUI();
    }

    void Update()
    {
        if (!isGamePlaying) return;

        if (timeRemaining > 0)
        {
            timeRemaining -= Time.deltaTime;
            if (timeRemaining < 0) timeRemaining = 0;
            UpdateUI();
        }
        else
        {
            EndGame();
        }
    }

    public void AddScore(int points)
    {
        if (!isGamePlaying) return;
        currentScore += points;
        UpdateUI();
    }

    void UpdateUI()
    {
        if (scoreText != null)
            scoreText.text = $"Score : {currentScore}";

        if (timerText != null)
            timerText.text = "Time : " + Mathf.CeilToInt(timeRemaining) + "s";
    }

    void EndGame()
    {
        isGamePlaying = false;
        Time.timeScale = 0f;

        SaveAndDisplayLeaderboard();

        if (gameOverPanel != null)
            gameOverPanel.SetActive(true);
    }

    void SaveAndDisplayLeaderboard()
    {
        string diffName = difficultyNames[currentDifficulty];
        string keyPrefix = "HighScore_" + diffName + "_";

        List<int> highScores = new List<int>();
        for (int i = 0; i < 5; i++)
        {
            highScores.Add(PlayerPrefs.GetInt(keyPrefix + i, 0));
        }

        highScores.Add(currentScore);
        highScores.Sort((a, b) => b.CompareTo(a));
        highScores = highScores.GetRange(0, 5);

        string board = $"<b>TIME IS UP ! </b>\nYour score : {currentScore}\n\n<b>--- TOP 5 ({diffName.ToUpper()}) ---</b>\n";
        for (int i = 0; i < 5; i++)
        {
            PlayerPrefs.SetInt(keyPrefix + i, highScores[i]);
            board += $"{i + 1}. {highScores[i]} pts\n";
        }
        PlayerPrefs.Save();

        if (leaderboardText != null)
            leaderboardText.text = board;
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
