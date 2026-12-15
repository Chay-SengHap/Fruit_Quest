using UnityEngine;

namespace GameManagement
{
    public class GameManager : MonoBehaviour
    {
        // Instance: The reference to our shared GameManager.
        public static GameManager Instance { get; private set; } 

        // Initial states
        public int Score { get; private set; }
        public int Lives { get; private set; } = 3;
        
        // Awake method
        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
        }

        // Increase score 
        public void AddScore(int points)
        {
            Score += points;
            Debug.Log($"Score: {Score}");
        }

        // Live decrease
        public void TakeDamage()
        {
            if (Lives <= 0) return;
            
            Lives--;
            Debug.Log($"Lives: {Lives}");
        }
    }
}