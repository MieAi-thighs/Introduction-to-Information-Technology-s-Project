using UnityEngine;
using UnityEngine.SceneManagement;
public class AudioManager : MonoBehaviour
{
    [Header("-----Audio Source-----")]
    [SerializeField] AudioSource audioSource;
    [SerializeField] AudioSource SFXSource;
    [Header("-----Audio Clip-----")]
    public AudioClip backGroundMainMenu;
    public AudioClip backGroundInGame;

    private void Start()
    {
        audioSource.clip = backGroundMainMenu;
        audioSource.Play();
    }

    public void PlaySFX(AudioClip clip)
    {
        SFXSource.PlayOneShot(clip);
    }
}
