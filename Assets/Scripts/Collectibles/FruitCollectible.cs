using System;
using GameManagement;
using UnityEngine;

namespace Collectibles
{
    [RequireComponent(typeof(Collider2D))]
    [RequireComponent(typeof(Animator))]
    public class FruitCollectible : MonoBehaviour
    {
        [SerializeField] private int points = 10;

        private bool isCollected = false;
        private Collider2D fruitCollider;
        private Animator animator;

        private void Awake()
        {
            fruitCollider = GetComponent<Collider2D>();
            animator = GetComponent<Animator>();
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (isCollected) return;

            if (!other.gameObject.CompareTag("Player")) return;

            if (other.TryGetComponent(out PlayerController player))
            {
                player.PlayCollectSound();
            }

            if (GameManager.Instance == null)
            {
                Debug.LogError("GameManager not found");
                return;
            }

            isCollected = true;

            // Fruit still visible but can't be collected again, wait for animator trigger to be invisible
            fruitCollider.enabled = false;

            // Alert animator that fruit is collected
            animator.SetTrigger("Collect");

            GameManager.Instance.CollectFruit(points);

        }

        private void DestroyFruit()
        {
            // Trigger as event in the FruitAnimation
            Destroy(gameObject);
        }
    }
}