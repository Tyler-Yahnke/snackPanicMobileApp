using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager instance;

    public int score = 0;
    public TextMeshProUGUI scoreText;

    public int lives = 3;
    public Image[] hearts; // drag 3 heart images here

    public Sprite fullHeart;
    public Sprite emptyHeart;

    public GameObject player;

    public GameObject gameOverScreen;

    public int level = 1;
    public int pointsPerLevel = 20;

    public TextMeshProUGUI levelText;
    public float speedMultiplier = 1f;

    float speedScaleMultiplier = 1f;
    float poopScaleMultiplier = 1f;

    public GameObject levelUpImage;
    public AudioClip fartSound;
    public AudioClip gameOverSound;
    public AudioClip eatSound;
    public AudioClip heartSound;
    public AudioClip levelupSound;
    public AudioClip powerUpSound;
    public AudioSource audioSource;


    public bool magnetActive = false;
    public float magnetDuration = 5f;
    public bool doublePointsActive = false;
    public float doublePointsDuration = 5f;
    private SpriteRenderer playerSprite;


    public TextMeshProUGUI highScoreText;
    public int highScore;
    

    void Awake()
    {
        instance = this;
    }

    void Start()
    {
        UpdateHearts();

        ApplyDifficulty();

        playerSprite = player.GetComponent<SpriteRenderer>();

        highScore = PlayerPrefs.GetInt("HighScore", 0);
        highScoreText.text = "Best: " + highScore;
    }

    void ApplyDifficulty()
    {
        int difficulty = DifficultySelector.selectedDifficulty;

        if (difficulty == 0) // Easy
        {
            speedMultiplier = 3f;
            speedScaleMultiplier = 1f;
            poopScaleMultiplier = 1f;
        }
        else if (difficulty == 1) // Medium
        {
            speedMultiplier = 4f;
            speedScaleMultiplier = 3f;
            poopScaleMultiplier = 3f;
        }
        else // Hard
        {
            speedMultiplier = 5f;
            speedScaleMultiplier = 5f;
            poopScaleMultiplier = 5f;
        }

        Debug.Log("Difficulty set → " + difficulty + " | Speed: " + speedMultiplier);
    }

    public void AddPoint()
    {
        if (doublePointsActive)
        {
            score += 2;
        }
        else
        {
            score += 1;
        }

        scoreText.text = score.ToString();


        if (score > highScore)
        {
            highScore = score;
            PlayerPrefs.SetInt("HighScore", highScore);
            PlayerPrefs.Save();

            highScoreText.text = "Best: " + highScore;
        }

        CheckLevelUp();
    }

    void CheckLevelUp()
    {
        int newLevel = (score / pointsPerLevel) + 1;

        if (newLevel > level)
        {
            level = newLevel;
            ScoreManager.instance.audioSource.PlayOneShot(ScoreManager.instance.levelupSound);
            StartCoroutine(ShowLevelUI());

            // 🔥 Get spawner
            foodSpawner spawner = FindAnyObjectByType<foodSpawner>();

            // 🔥 Increase speed based on difficulty
            speedMultiplier += 0.3f * speedScaleMultiplier;

            // 🔥 Increase poop spawn based on difficulty
            spawner.poopSpawnChance += 0.02f * poopScaleMultiplier;

            // Clamp poop so it doesn’t get crazy
            spawner.poopSpawnChance = Mathf.Clamp(spawner.poopSpawnChance, 0.1f, 0.25f); ;

            // Debug AFTER updating
            Debug.Log($"LEVEL {level} | Speed {speedMultiplier} | Poop {spawner.poopSpawnChance}");

        }
    }

    IEnumerator ShowLevelUI()
    {
        // Set text
        levelText.text = level.ToString();

        // Show both
        levelText.gameObject.SetActive(true);
        levelUpImage.SetActive(true);

        // Optional: reset scale for animation
        levelUpImage.transform.localScale = Vector3.zero;

        float duration = 0.3f;
        float time = 0f;

        // POP animation
        while (time < duration)
        {
            time += Time.deltaTime;
            float scale = Mathf.Lerp(0f, 1.2f, time / duration);
            levelUpImage.transform.localScale = Vector3.one * scale;
            yield return null;
        }

        levelUpImage.transform.localScale = Vector3.one;

        // 👇 SINGLE SOURCE OF TRUTH FOR TIMING
        float displayTime = 1.5f;
        yield return new WaitForSeconds(displayTime);

        // Hide both at same time
        levelText.gameObject.SetActive(false);
        levelUpImage.SetActive(false);
    }


    public void LoseLife()
    {
        lives--;
        Debug.Log("LOSE LIFE CALLED. Lives now: " + lives);

        UpdateHearts();

        if (lives <= 0)
        {
            gameOver();
        }
    }

    void UpdateHearts()
    {
        for (int i = 0; i < hearts.Length; i++)
        {
            if (i < lives)
            {

                hearts[i].sprite = fullHeart;
            }
            else
            {
                hearts[i].sprite = emptyHeart;
            }
        }
    }

    public void GainLife()
    {
        if (lives < 3)
        {
            lives++;
            ScoreManager.instance.audioSource.PlayOneShot(ScoreManager.instance.heartSound);

            UpdateHearts();

            Debug.Log("GAINED LIFE. Lives now: " + lives);
        }
    }


    public void ActivateMagnet()
    {
        StopCoroutine("MagnetRoutine"); // reset if already active
        StartCoroutine(MagnetRoutine());
    }

    IEnumerator MagnetRoutine()
    {
        magnetActive = true;
        EnableGlow();
        Debug.Log("MAGNET ON");

        ScoreManager.instance.audioSource.PlayOneShot(ScoreManager.instance.powerUpSound);

        yield return new WaitForSeconds(magnetDuration);

        magnetActive = false;
        Debug.Log("MAGNET OFF");
        if (!doublePointsActive)
            DisableGlow();
    }

    public void ActivateDoublePoints()
    {
        StopCoroutine("DoublePointsRoutine");
        StartCoroutine(DoublePointsRoutine());
    }

    IEnumerator DoublePointsRoutine()
    {
        doublePointsActive = true;
        EnableGlow();

        Debug.Log("X2 ON");
        ScoreManager.instance.audioSource.PlayOneShot(ScoreManager.instance.powerUpSound);

        yield return new WaitForSeconds(doublePointsDuration);

        doublePointsActive = false;
        if (!magnetActive)
            DisableGlow();
        Debug.Log("X2 OFF");
    }

    void EnableGlow()
    {
        playerSprite.color = new Color(1f, 1f, 0.5f); // soft yellow glow
    }

    void DisableGlow()
    {
        playerSprite.color = Color.white;
    }


    public void restartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void LoadMainMenu()
    {
        Time.timeScale = 1f; // reset in case you added slow motion
        SceneManager.LoadScene("MainMenu"); // use your exact scene name
    }

    public void gameOver()
    {

        audioSource.PlayOneShot(gameOverSound);
 

        gameOverScreen.SetActive(true);

        player.GetComponent<Eating_Animation>().TriggerGameOver();
    }
}