using GameManagement;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace UI
{
    public class HUDManager : MonoBehaviour
    {
        [SerializeField] private TMP_Text scoreText;
        [SerializeField] private TMP_Text fruitText;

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
            gameManager.OnFruitCollectedChanged += UpdateFruit;

            UpdateScore(gameManager.Score);
            UpdateLives(gameManager.Lives);
            UpdateFruit(gameManager.CollectedFruits);
        }

        private void OnDestroy()
        {
            if (gameManager != null)
            {
                gameManager.OnScoreChanged -= UpdateScore;
                gameManager.OnLivesChanged -= UpdateLives;
                gameManager.OnFruitCollectedChanged -= UpdateFruit;
            }
        }

        private void UpdateScore(int score)
        {
            scoreText.text = $"Score: {score}";
        }

        private void UpdateFruit(int fruits)
        {
            if (fruitText != null)
            {
                fruitText.text = $"{fruits}/{gameManager.RequiredFruits}";
            }
        }

        private void UpdateLives(int lives)
        {
            for (int i = 0; i < hearts.Length; i++)
            {
                hearts[i].sprite = (i < lives) ? fullHeart : emptyHeart;
            }
        }


    }
}
