using System.Collections;
using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public GameObject obstaclePrefab;
    public Transform spawnPoint;
    public float spawnRate = 1.2f;
    public float minSpawnRate = 0.3f;
    public float obstacleSpeed = 5f;
    public float maxObstacleSpeed = 15f;
    public TMP_Text scoreText;
    public TMP_Text livesText;

    private int score = 0;
    private bool isGameActive = false;
    private float currentSpawnRate;
    private float currentObstacleSpeed;

    private void Awake()
    {
        if (Instance == null) Instance = this;
    }

    public void StartGame()
    {
        isGameActive = true;
        score = 0;
        currentSpawnRate = spawnRate;
        currentObstacleSpeed = obstacleSpeed;
        UpdateScoreText();
        
        // Resetear vidas del jugador
        PlayerController playerCtrl = FindObjectOfType<PlayerController>(true);
        if (playerCtrl != null)
        {
            playerCtrl.ResetLives();
        }

        StartCoroutine(SpawnObstacles());
        StartCoroutine(AddScoreRoutine());
        StartCoroutine(IncreaseDifficulty());
    }

    private IEnumerator SpawnObstacles()
    {
        while (isGameActive)
        {
            float randomX = Random.Range(-7f, 7f);
            Vector3 spawnPos = new Vector3(randomX, spawnPoint.position.y, 0);
            GameObject newObstacle = Instantiate(obstaclePrefab, spawnPos, Quaternion.identity);
            newObstacle.SetActive(true);
            
            // Aplicar la velocidad actual al obstáculo
            Obstacle obsScript = newObstacle.GetComponent<Obstacle>();
            if (obsScript != null)
            {
                obsScript.speed = currentObstacleSpeed;
            }
            
            yield return new WaitForSeconds(currentSpawnRate);
        }
    }

    private IEnumerator AddScoreRoutine()
    {
        while (isGameActive)
        {
            yield return new WaitForSeconds(1f);
            score += 10;
            UpdateScoreText();
        }
    }

    private IEnumerator IncreaseDifficulty()
    {
        while (isGameActive)
        {
            yield return new WaitForSeconds(10f); // Cada 10 segundos
            
            // Reducir el tiempo entre spawns (más enemigos)
            currentSpawnRate = Mathf.Max(minSpawnRate, currentSpawnRate - 0.1f);
            
            // Aumentar la velocidad de los obstáculos
            currentObstacleSpeed = Mathf.Min(maxObstacleSpeed, currentObstacleSpeed + 0.8f);
            
            Debug.Log($"¡Dificultad aumentada! SpawnRate: {currentSpawnRate:F1}s, Speed: {currentObstacleSpeed:F1}");
        }
    }

    private void UpdateScoreText()
    {
        if (scoreText != null)
            scoreText.text = "Score: " + score;
    }

    public void UpdateLives(int lives)
    {
        if (livesText != null)
            livesText.text = "Vidas: " + lives;
    }

    public void GameOver()
    {
        isGameActive = false;
        StopAllCoroutines();
        
        // Guardar puntaje en Firebase
        if (LeaderboardManager.Instance != null)
        {
            LeaderboardManager.Instance.SaveScore(score);
        }

        UIManager.Instance.ShowGameOver(score);
        
        // Limpiar obstáculos
        GameObject[] obstacles = GameObject.FindGameObjectsWithTag("Obstacle");
        foreach (GameObject obs in obstacles)
        {
            Destroy(obs);
        }
    }

    public void QuitGame()
    {
        isGameActive = false;
        StopAllCoroutines();

        // Limpiar obstáculos
        GameObject[] obstacles = GameObject.FindGameObjectsWithTag("Obstacle");
        foreach (GameObject obs in obstacles)
        {
            Destroy(obs);
        }

        // Ocultar jugador
        PlayerController playerCtrl = FindObjectOfType<PlayerController>(true);
        if (playerCtrl != null)
            playerCtrl.gameObject.SetActive(false);

        UIManager.Instance.ShowMainMenu();
    }
}
