using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
    [SerializeField] private GameObject _settings;

    private void Start()
    {
        SoundManager.Instance.PlayMusic("Menu");
    }

    public void StartButton()
    {
        SoundManager.Instance.PlaySFX("ChangeView");
        SceneManager.LoadScene("Game");
    }

    public void OnSettingButton()
    {
        SoundManager.Instance.PlaySFX("Tap");
        _settings.SetActive(!_settings.activeSelf);
    }
}
