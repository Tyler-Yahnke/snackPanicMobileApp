using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class foodMovement : MonoBehaviour
{
    public float moveSpeed = 15;
    public bool isCorrect = true;
    public float deadzone = -45;
    public TextMeshProUGUI scoreText;
    public GameObject gameOverScreen;
    public bool isHeart = false;
    public AudioClip fartSound;
    private AudioSource audioSource;
    public float magnetSpeed = 10f;
    public bool isMagnet = true;
    public bool isDoublePoints;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

void Update()
{
    if (ScoreManager.instance.magnetActive && isCorrect)
    {
        Transform player = ScoreManager.instance.player.transform;

        // Move toward player
        transform.position = Vector2.MoveTowards(
            transform.position,
            player.position,
            magnetSpeed * Time.deltaTime
        );
    }
    else
    {
        // Normal movement
        transform.Translate(
            Vector2.left * moveSpeed * ScoreManager.instance.speedMultiplier * Time.deltaTime
        );
    }

    if (transform.position.x < deadzone)
    {
        Destroy(gameObject);
    }
}

private void OnTriggerEnter2D(Collider2D other)
{
    if (other.CompareTag("Player"))
    {
        // ✅ SAFE CHECK
        EatEffect effect = GetComponent<EatEffect>();
        if (effect != null)
        {
            effect.PlayEffect();
        }

        if (isMagnet)
        {
            ScoreManager.instance.ActivateMagnet();
        }
        else if (isDoublePoints)
        {
            ScoreManager.instance.ActivateDoublePoints();
        }
        else if (isHeart)
        {
            ScoreManager.instance.GainLife();
        }
        else if (isCorrect)
        {
            ScoreManager.instance.audioSource.PlayOneShot(ScoreManager.instance.eatSound);
            ScoreManager.instance.AddPoint();
        }
        else
        {
            ScoreManager.instance.audioSource.PlayOneShot(ScoreManager.instance.fartSound);
            ScoreManager.instance.LoseLife();
        }

        Destroy(gameObject);
    }
}

    public void restartGame()
    {
        //Debug.Log("Game Over Log");
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void gameOver()
    {
        gameOverScreen.SetActive(true);
    }
}