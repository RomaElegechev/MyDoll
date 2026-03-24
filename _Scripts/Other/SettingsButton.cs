using UnityEngine;
using UnityEngine.EventSystems;

public class SettingsButton : MonoBehaviour, IPointerDownHandler
{
    [SerializeField] private GameObject _settings;

    public void OnPointerDown(PointerEventData eventData)
    {
        SoundManager.Instance.PlaySFX("Tap");
        _settings.SetActive(!_settings.activeSelf);
    }
}
