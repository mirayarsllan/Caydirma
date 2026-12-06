using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class PlayerAudio : MonoBehaviour
{
    [Header("Ses Dosyaları")]
    [SerializeField] private AudioClip jumpSound;
    [SerializeField] private AudioClip collisionSound;
    [SerializeField] private AudioClip slideSound;

    private AudioSource audioSource;
    private PlayerController player;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        player = GetComponent<PlayerController>();
    }

    private void OnEnable()
    {
        if (player == null) return;

        player.Zipladi += PlayJump;
        player.Egildi += PlaySlide;
        player.EngeleCarpti += PlayCollision;
    }

    private void OnDisable()
    {
        if (player == null) return;

        player.Zipladi -= PlayJump;
        player.Egildi -= PlaySlide;
        player.EngeleCarpti -= PlayCollision;
    }

    private void PlayJump()
    {
        audioSource.PlayOneShot(jumpSound);
    }

    private void PlaySlide()
    {
        audioSource.PlayOneShot(slideSound);
    }

    private void PlayCollision()
    {
        audioSource.PlayOneShot(collisionSound);
    }
}