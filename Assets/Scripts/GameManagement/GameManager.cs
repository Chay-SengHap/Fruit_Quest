using UnityEngine;
using System;
using UnityEngine.SceneManagement;

namespace GameManagement
{
    public class GameManager : MonoBehaviour
    {
        [SerializeField] private float damageCooldown = 1f;
        [SerializeField] private string nextSceneName;
        [SerializeField] private string menuSceneName = "MainMenu";
        private float nextDamageTime = 0f;
        private bool levelEnded = false;

        // Instance: The reference to our shared GameManager.
        public static GameManager Instance { get; private set; }

        public event Action<int> OnScoreChanged;
        public event Action<int> OnLivesChanged;
        public event Action OnGameOver;
        public event Action OnVictory;


        // Initial states
        private static int _score = 0;
        private static int _lives = 3;
        private static int _levelStartScore = 0;   // score when this level began

        public int Score => _score;
        public int Lives => _lives;


        // Awake method
        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            Time.timeScale = 1f;
        }

        [ContextMenu("Test Damage")]
        public void TestDamage()
        {
            TakeDamage();
        }

        // Increase score 
        public void AddScore(int points)
        {
            _score += points;

            // Notify all subscribers and sent them an updated score
            OnScoreChanged?.Invoke(Score);

            Debug.Log($"Score: {Score}");
        }

        // Live decrease
        public void TakeDamage()
        {
            // Ignore damage if the level ended or the player was just hit
            if (levelEnded || Time.time < nextDamageTime) return;

            // Start the cooldown so one hit costs only one life
            nextDamageTime = Time.time + damageCooldown;

            _lives--;

            // Notify all subscribers and sent them an updated lives
            OnLivesChanged?.Invoke(Lives);

            if (Lives <= 0)
            {
                levelEnded = true;       // remember the level is over
                Time.timeScale = 0f;     // freeze the game
                Debug.Log("Game Over");
                OnGameOver?.Invoke();    // tell the Game Over screen to show
            }

            Debug.Log($"Lives: {Lives}");

        }

        [ContextMenu("Test Restart")]
        public void RestartLevel()
        {
            _score = _levelStartScore;   // remove only this level's points
            _lives = 3;
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }

        [ContextMenu("Test Victory")]
        public void CompleteLevel()
        {
            if (levelEnded) return;
            levelEnded = true;

            if (!string.IsNullOrEmpty(nextSceneName))
            {
                _levelStartScore = _score;
                SceneManager.LoadScene(nextSceneName);
                return;
            }

            Time.timeScale = 0f;
            Debug.Log("Uraaaaaaaaaaaaaaaaaaaaa");
            OnVictory?.Invoke();
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        public static void StartNewRun()
        {
            _score = 0;
            _lives = 3;
            _levelStartScore = 0;
            Time.timeScale = 1f;
        }

        [ContextMenu("Test Go To Menu")]
        public void GoToMenu()
        {
            StartNewRun();   // reset score and lives
            SceneManager.LoadScene(menuSceneName);
        }





        public void LoadNextLevel()
        {
            Time.timeScale = 1f;
            _levelStartScore = _score;

            if (!string.IsNullOrEmpty(nextSceneName))
            {
                SceneManager.LoadScene(nextSceneName);
                return;
            }

            int nextIndex = SceneManager.GetActiveScene().buildIndex + 1;
            if (nextIndex < SceneManager.sceneCountInBuildSettings)
            {
                SceneManager.LoadScene(nextIndex);
            }
            else
            {
                GoToMenu();
            }
        }
    }



}