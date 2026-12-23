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



        [Header("Audio")]
        [SerializeField] private AudioSource bgMusic;      // drag child AudioSource inside bg_audio
        [SerializeField] private AudioSource sfxSource;    // AudioSource on GameOver Screen (Play On Awake OFF)
        [SerializeField] private AudioClip loseSound;
        [SerializeField] private AudioClip winSound;


        // drag chisper-8-bit-lose-life-634767.mp3

        private void Start()
        {
            if (gameOverScreen != null) gameOverScreen.SetActive(false);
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

            if (bgMusic != null) bgMusic.Stop();

            if (loseSound != null && sfxSource != null)
            {
                sfxSource.PlayOneShot(loseSound);
            }


        }

        public void ShowVictory()
        {
            if (victoryScreen != null) victoryScreen.SetActive(true);

            if (bgMusic != null) bgMusic.Stop();

            if (winSound != null && sfxSource != null)
            {
                sfxSource.PlayOneShot(winSound);
            }
        }



        public void OnRetryClicked()
        {
            GameManager.Instance?.RestartLevel();
        }

        public void OnMainMenuClicked()
        {
            GameManager.Instance?.GoToMenu();
        }

        public void OnNextLevelClicked()
        {
            GameManager.Instance?.LoadNextLevel();
        }






    }
}