using UnityEngine;
using UnityEngine.SceneManagement;
using YoyoPVP.Combat;

namespace YoyoPVP.Core
{
    /// <summary>
    /// Singleton game manager for state management.
    /// Handles player/enemy spawning, win/lose conditions, and restart.
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        [Header("Game Settings")]
        [SerializeField] private int enemiesPerWave = 3;
        [SerializeField] private float spawnRadius = 8f;
        [SerializeField] private float timeBetweenWaves = 3f;

        [Header("Prefabs")]
        [SerializeField] private GameObject playerPrefab;
        [SerializeField] private GameObject basicEnemyPrefab;

        [Header("Spawn Points")]
        [SerializeField] private Transform playerSpawnPoint;
        [SerializeField] private Transform[] enemySpawnPoints;

        [Header("UI References")]
        [SerializeField] private GameObject gameOverUI;
        [SerializeField] private GameObject victoryUI;

        // Game State
        private int currentWave = 0;
        private int enemiesRemaining = 0;
        private int totalEnemiesKilled = 0;
        private bool gameIsOver = false;
        private GameObject playerInstance;

        public int CurrentWave => currentWave;
        public int EnemiesRemaining => enemiesRemaining;
        public int TotalKills => totalEnemiesKilled;
        public bool IsGameOver => gameIsOver;

        private void Awake()
        {
            // Singleton pattern
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }

        private void Start()
        {
            StartGame();
        }

        private void Update()
        {
            // Quick restart with R key
            if (gameIsOver && Input.GetKeyDown(KeyCode.R))
            {
                RestartGame();
            }

            // Escape to quit
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                Application.Quit();
            }
        }

        /// <summary>
        /// Initializes the game.
        /// </summary>
        public void StartGame()
        {
            gameIsOver = false;
            currentWave = 0;
            totalEnemiesKilled = 0;

            // Hide UI
            if (gameOverUI != null) gameOverUI.SetActive(false);
            if (victoryUI != null) victoryUI.SetActive(false);

            SpawnPlayer();
            StartNextWave();
        }

        private void SpawnPlayer()
        {
            if (playerPrefab == null)
            {
                Debug.LogWarning("Player prefab not assigned! Looking for existing player...");
                playerInstance = GameObject.FindGameObjectWithTag("Player");
                return;
            }

            Vector3 spawnPos = playerSpawnPoint != null ? playerSpawnPoint.position : Vector3.zero;
            playerInstance = Instantiate(playerPrefab, spawnPos, Quaternion.identity);

            // Subscribe to player death
            DamageSystem playerHealth = playerInstance.GetComponent<DamageSystem>();
            if (playerHealth != null)
            {
                playerHealth.OnDeath += OnPlayerDeath;
            }
        }

        /// <summary>
        /// Spawns the next wave of enemies.
        /// </summary>
        public void StartNextWave()
        {
            if (gameIsOver) return;

            currentWave++;
            int enemiesToSpawn = enemiesPerWave + (currentWave - 1); // More enemies each wave

            Debug.Log($"Starting Wave {currentWave} with {enemiesToSpawn} enemies!");

            for (int i = 0; i < enemiesToSpawn; i++)
            {
                SpawnEnemy();
            }
        }

        private void SpawnEnemy()
        {
            if (basicEnemyPrefab == null)
            {
                Debug.LogWarning("Enemy prefab not assigned!");
                return;
            }

            Vector3 spawnPos;
            
            if (enemySpawnPoints != null && enemySpawnPoints.Length > 0)
            {
                // Use predefined spawn points
                int index = Random.Range(0, enemySpawnPoints.Length);
                spawnPos = enemySpawnPoints[index].position;
            }
            else
            {
                // Random spawn around player
                Vector2 randomDir = Random.insideUnitCircle.normalized;
                spawnPos = (playerInstance != null ? playerInstance.transform.position : Vector3.zero) 
                           + (Vector3)(randomDir * spawnRadius);
            }

            GameObject enemy = Instantiate(basicEnemyPrefab, spawnPos, Quaternion.identity);
            enemiesRemaining++;

            // Subscribe to enemy death
            DamageSystem enemyHealth = enemy.GetComponent<DamageSystem>();
            if (enemyHealth != null)
            {
                enemyHealth.OnDeath += OnEnemyDeath;
            }
        }

        private void OnEnemyDeath()
        {
            enemiesRemaining--;
            totalEnemiesKilled++;

            Debug.Log($"Enemy killed! Remaining: {enemiesRemaining}, Total kills: {totalEnemiesKilled}");

            if (enemiesRemaining <= 0)
            {
                // Wave complete
                Debug.Log($"Wave {currentWave} complete!");
                Invoke(nameof(StartNextWave), timeBetweenWaves);
            }
        }

        private void OnPlayerDeath()
        {
            Debug.Log("Player died! Game Over.");
            GameOver(false);
        }

        /// <summary>
        /// Ends the game.
        /// </summary>
        public void GameOver(bool victory)
        {
            gameIsOver = true;

            if (victory)
            {
                Debug.Log("Victory!");
                if (victoryUI != null) victoryUI.SetActive(true);
            }
            else
            {
                Debug.Log("Game Over!");
                if (gameOverUI != null) gameOverUI.SetActive(true);
            }
        }

        /// <summary>
        /// Restarts the current scene.
        /// </summary>
        public void RestartGame()
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }

        /// <summary>
        /// Loads a specific scene.
        /// </summary>
        public void LoadScene(string sceneName)
        {
            SceneManager.LoadScene(sceneName);
        }
    }
}
