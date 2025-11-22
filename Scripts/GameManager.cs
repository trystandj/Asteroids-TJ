using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    
    public AudioManager audioManager;

    public Player player;
    public ParticleSystem explosionEffect;

    public TMP_Text scoreText; 
    public TMP_Text livesText;

    public GameObject gameOverUI;  

    public float respawnDelay = 3f;

    public int lives = 3;
    public int score = 0;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        UpdateUI();
    }

    private void SetScore(int newScore)
    {
        score = newScore;
        UpdateUI();
    }

    private void SetLives(int newLives)
    {
        lives = newLives;
        UpdateUI();
    }

    public void AsteroidDestroyed(Asteroid asteroid)
    {
        AudioManager.Instance.PlaySound(AudioManager.Instance.explosionClip);
        
        explosionEffect.transform.position = asteroid.transform.position;
        explosionEffect.Play();

        

        if (asteroid.size < 0.7f)
            SetScore(score + 100);
        else if (asteroid.size < 1.4f)
            SetScore(score + 50);
        else
            SetScore(score + 25);
    }

    public void PlayerDied()
    {
        explosionEffect.transform.position = player.transform.position;
        explosionEffect.Play();

        SetLives(lives - 1);

        if (lives <= 0)
        {
            GameOver();
            return;
        }

        Invoke(nameof(RespawnPlayer), player.respawnDelay);
    }

    private void Respawn()
    {
        player.transform.position = Vector3.zero;
        player.gameObject.SetActive(true);

    
        player.gameObject.layer = LayerMask.NameToLayer("Invulnerable");

        
        Invoke(nameof(EndInvulnerability), player.respawnInvulnerability);
    }

    private void EndInvulnerability()
    {
        player.gameObject.layer = LayerMask.NameToLayer("player");
    }
    private void RespawnPlayer()
    {
        player.gameObject.SetActive(false);

        explosionEffect.transform.position = player.transform.position;
        explosionEffect.Play();

        if (lives <= 0)
        {
            GameOver();
        }
        else
        {
            Invoke(nameof(Respawn), player.respawnDelay);
        }
    }

    private void UpdateUI()
    {
        if (scoreText != null)
            scoreText.text = "Score: " + score;

        if (livesText != null)
            livesText.text = "Lives: " + lives;
    }

    private void GameOver()
    {
        Debug.Log("Game Over!");

        // disable player
        player.gameObject.SetActive(false);

        // show game over UI
        if (gameOverUI != null)
            gameOverUI.SetActive(true);
    }
}
