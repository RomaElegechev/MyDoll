using UnityEngine;
using UnityEngine.EventSystems;

[RequireComponent(typeof(SpriteRenderer))]

public class MusicButton : MonoBehaviour, IPointerDownHandler
{
    private SpriteRenderer _spriteRenderer;
    private bool _pressed = false;

    private void Awake()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void Start()
    {
        if (!SoundManager.Instance.MusicEnabled) _spriteRenderer.color = new Color(1, 0, 0, 1);
        else _spriteRenderer.color = new Color(1, 1, 1, 1);
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        SoundManager.Instance.ChangeMusicEnabled();
        SoundManager.Instance.PlaySFX("ViewChange");
        if (!SoundManager.Instance.MusicEnabled) _spriteRenderer.color = new Color(1, 0, 0, 1);
        else _spriteRenderer.color = new Color(1, 1, 1, 1);
        _pressed = !_pressed;
    }
}
