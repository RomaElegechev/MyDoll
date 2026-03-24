using UnityEngine;

[RequireComponent(typeof(AudioSource))]

public class SoundManager : MonoBehaviour
{
    [SerializeField] private SoundSO _soundLibrary;
    [SerializeField] private SoundSO _musicLibrary;

    public bool MusicEnabled => _musicEnabled;
    public bool SoundEnabled => _soundEnabled;

    private bool _musicEnabled = true;
    private bool _soundEnabled = true;

    public static SoundManager Instance { get; private set; }

    private AudioSource _audioSource;

    private void Awake()
    {
        Instance = this;
        _audioSource = GetComponent<AudioSource>();

        DontDestroyOnLoad(gameObject);
    }

    public void PlaySFX(string NameClip, float volume = 1f)
    {
        if (_soundEnabled)
        {
            GameObject sound = new GameObject("OneShotSFX");
            AudioClip clip = _soundLibrary.GetClipByName(NameClip);

            if (clip == null) return;

            AudioSource audioSource = sound.AddComponent<AudioSource>();
            audioSource.volume = volume;
            audioSource.pitch = UnityEngine.Random.Range(0.85f, 1.15f);
            audioSource.clip = clip;
            audioSource.Play();

            Destroy(sound, clip.length + 0.1f);
        }
    }

    public void PlayMusic(string state, float volume = 1f)
    {
        AudioClip clip = _musicLibrary.GetClipByName(state);

        if (clip == null) return;

        _audioSource.clip = clip;
        if (_musicEnabled) _audioSource.volume = volume;
        _audioSource.Play();
    }

    public void ChangeMusicEnabled()
    {
        if (_musicEnabled) _audioSource.volume = 0;
        else _audioSource.volume = 1f;

        _musicEnabled = !_musicEnabled;
    }
    public void ChangeSoundEnabled() => _soundEnabled = !_soundEnabled;
}
