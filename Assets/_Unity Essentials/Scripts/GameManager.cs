using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using System.Collections;
using System.Collections.Generic;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("Paramètres de la partie")]
    public float gameDuration = 60f;
    private float timeRemaining;
    public int currentScore = 0;
    private bool isGamePlaying = false;

    // nombre de fromages qui donnent des points encore a attraper
    private int cheesesLeft = 0;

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
    public TextMeshProUGUI cheeseText;
    public GameObject gameOverPanel;
    public TextMeshProUGUI leaderboardText;

    [Header("Victoire")]
    public TextMeshProUGUI winText;
    public ParticleSystem winConfetti;
    public AudioSource winSound;
    public float winDelay = 2.5f; // temps de l'anim avant d'afficher le classement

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
        if (winText != null) winText.gameObject.SetActive(false);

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

        // on compte les fromages a points positifs du niveau choisi
        cheesesLeft = CountGoodCheeses(GetGroup(difficultyIndex));

        if (startPanel != null) startPanel.SetActive(false);
        if (gameOverPanel != null) gameOverPanel.SetActive(false);

        isGamePlaying = true;
        Time.timeScale = 1f;
        UpdateUI();
    }

    GameObject GetGroup(int index)
    {
        if (index == 0) return easyCheesesGroup;
        if (index == 1) return mediumCheesesGroup;
        return hardCheesesGroup;
    }

    int CountGoodCheeses(GameObject group)
    {
        if (group == null) return 0;

        int count = 0;
        foreach (Collectible c in group.GetComponentsInChildren<Collectible>())
        {
            // les fromages pieges (points negatifs) ne comptent pas
            if (c.pointValue > 0) count++;
        }
        return count;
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
            EndGame(false); // temps ecoule = perdu
        }
    }

    public void AddScore(int points)
    {
        if (!isGamePlaying) return;
        currentScore += points;

        if (points > 0)
        {
            cheesesLeft--;
            UpdateUI();

            // plus de fromages a attraper = gagne
            if (cheesesLeft <= 0)
            {
                EndGame(true);
            }
            return;
        }

        UpdateUI();
    }

    void UpdateUI()
    {
        if (scoreText != null)
            scoreText.text = "SCORE  " + currentScore;

        if (timerText != null)
        {
            // affichage en minutes:secondes, ex 0:34
            int seconds = Mathf.CeilToInt(timeRemaining);
            timerText.text = "TIME  " + (seconds / 60) + ":" + (seconds % 60).ToString("00");

            // le chrono passe en rouge sur les 10 dernieres secondes
            if (timeRemaining <= 10f) timerText.color = new Color(1f, 0.35f, 0.35f);
            else timerText.color = Color.white;
        }

        if (cheeseText != null)
            cheeseText.text = "CHEESES LEFT  " + cheesesLeft;
    }

    void EndGame(bool won)
    {
        if (!isGamePlaying) return; // evite de finir la partie 2 fois
        isGamePlaying = false;
        Time.timeScale = 0f;

        SaveAndDisplayLeaderboard(won);

        if (won)
        {
            StartCoroutine(WinSequence());
        }
        else
        {
            if (gameOverPanel != null) gameOverPanel.SetActive(true);
        }
    }

    IEnumerator WinSequence()
    {
        if (winSound != null) winSound.Play();

        if (winConfetti != null)
        {
            var main = winConfetti.main;
            main.useUnscaledTime = true; // sinon les particules restent figees a cause du timeScale = 0
            winConfetti.Play();
        }

        if (winText != null)
        {
            int timeUsed = Mathf.CeilToInt(gameDuration - timeRemaining);
            winText.text = "YOU WIN !\n<size=40%>ALL CHEESES IN " + timeUsed + "s</size>";
            winText.gameObject.SetActive(true);

            // effet pop : le texte grossit un peu trop puis revient a sa taille normale
            float duration = 0.5f;
            float t = 0f;
            while (t < duration)
            {
                t += Time.unscaledDeltaTime;
                float p = Mathf.Clamp01(t / duration);

                float scale;
                if (p < 0.7f) scale = Mathf.Lerp(0f, 1.2f, p / 0.7f);
                else scale = Mathf.Lerp(1.2f, 1f, (p - 0.7f) / 0.3f);

                winText.transform.localScale = Vector3.one * scale;
                yield return null;
            }
            winText.transform.localScale = Vector3.one;
        }

        // on laisse le temps de voir l'anim, puis on affiche le classement
        yield return new WaitForSecondsRealtime(winDelay);

        if (winText != null) winText.gameObject.SetActive(false);
        if (gameOverPanel != null) gameOverPanel.SetActive(true);
    }

    void SaveAndDisplayLeaderboard(bool won)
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

        // gros titre en couleur : jaune si gagne, rouge si temps ecoule
        string board;
        if (won) board = "<size=150%><color=#FFD23F>YOU WIN !</color></size>\n\n";
        else board = "<size=150%><color=#FF5A5A>TIME IS UP !</color></size>\n\n";

        board += "YOUR SCORE : <color=#FFD23F>" + currentScore + "</color>\n\n";
        board += "<size=80%>TOP 5 - " + diffName.ToUpper() + "</size>\n";

        bool highlighted = false;
        for (int i = 0; i < 5; i++)
        {
            PlayerPrefs.SetInt(keyPrefix + i, highScores[i]);

            string line = (i + 1) + ".  " + highScores[i] + " pts";

            // on surligne le score de la partie en jaune
            if (!highlighted && highScores[i] == currentScore)
            {
                line = "<color=#FFD23F>" + line + "</color>";
                highlighted = true;
            }

            board += line + "\n";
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