using GameManagement;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace UI
{
    public class HUDManager : MonoBehaviour
    {
        [SerializeField] private TMP_Text scoreText;

        [SerializeField] private Image[] hearts;
        [SerializeField] private Sprite fullHeart;
        [SerializeField] private Sprite emptyHeart;
        private GameManager gameManager;
        
        private void Start()
        {
            gameManager = GameManager.Instance;

            if (gameManager == null) 
            {
                Debug.LogError("GameManager not found.");
                return;
            }

            gameManager.OnScoreChanged += UpdateScore;
            gameManager.OnLivesChanged += UpdateLives;
            
            UpdateScore(gameManager.Score);
            UpdateLives(gameManager.Lives);
        }

        private void OnDestroy()
        {
            if (gameManager != null)
            {
                gameManager.OnScoreChanged -= UpdateScore;
                gameManager.OnLivesChanged -= UpdateLives;
            }
        }
        
        private void UpdateScore(int score)
        {
            scoreText.text = $"Score: {score}";
        }

        private void UpdateLives(int lives)
        {
            for(int i=0;i<hearts.Length;i++)
            {
                hearts[i].sprite = (i < lives) ? fullHeart : emptyHeart;
            }
        }
        
        
    }
}