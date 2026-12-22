using System;
using GameManagement;
using UnityEngine;

namespace UI
{
    public class ResultScreens : MonoBehaviour
    {
        [SerializeField] private GameObject gameOverScreen;
        [SerializeField] private GameObject victoryScreen;
        private GameManager gameManager;

        private void Start()
        {
            if(gameOverScreen != null)  gameOverScreen.SetActive(false);
            if (victoryScreen != null) victoryScreen.SetActive(false);
            
            gameManager = GameManager.Instance;
            if (gameManager == null) return;
            
            gameManager.OnGameOver += ShowGameOver;
            gameManager.OnVictory += ShowVictory;
        }

        private void OnDestroy()
        {
            if (gameManager == null) return;
            
            gameManager.OnGameOver -= ShowGameOver;
            gameManager.OnVictory -= ShowVictory;
        }

        private void ShowGameOver()
        {
            if (gameOverScreen != null) gameOverScreen.SetActive(true);
        }

        public void ShowVictory()
        {
            if (victoryScreen != null) victoryScreen.SetActive(true);
        }
    }
}