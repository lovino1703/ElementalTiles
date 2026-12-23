using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("Nguồn phát âm thanh")]
    [SerializeField] private AudioSource audioSource;

    [Header("Danh sách Âm thanh (Audio Clips)")]
    [SerializeField] private AudioClip placeSound;
    [SerializeField] private AudioClip reactSound;
    [SerializeField] private AudioClip scoreSound;
    [SerializeField] private AudioClip freezeSound;   // <--- MỚI: Tiếng đóng băng

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    public void PlayPlaceSound()
    {
        if (audioSource != null && placeSound != null) audioSource.PlayOneShot(placeSound);
    }

    public void PlayReactSound()
    {
        if (audioSource != null && reactSound != null) audioSource.PlayOneShot(reactSound);
    }

    public void PlayScoreSound()
    {
        if (audioSource != null && scoreSound != null) audioSource.PlayOneShot(scoreSound);
    }

    // <--- MỚI: Hàm gọi tiếng đóng băng
    public void PlayFreezeSound()
    {
        if (audioSource != null && freezeSound != null) audioSource.PlayOneShot(freezeSound);
    }
}