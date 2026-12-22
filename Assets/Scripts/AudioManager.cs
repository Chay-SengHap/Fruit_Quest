using UnityEngine;

public class AudioManager : MonoBehaviour
{
    [Header("Audio Source")]
    [SerializeField] AudioSource musicSource;
    [SerializeField] AudioSource SFXSource;

    [Header("Audio Source")]
    public AudioClip background;
    public AudioClip jump;
    public AudioClip win;
    public AudioClip lose;
    public AudioClip collectApple;
    public AudioClip respawn;

    
}
