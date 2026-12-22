using GameManagement;
using UnityEngine;

public class WinPoint : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.TryGetComponent(out PlayerController player))
        {
            GameManager.Instance?.CompleteLevel();
        }
    }
}