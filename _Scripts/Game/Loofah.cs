using UnityEngine;
using UnityEngine.EventSystems;

public class Loofah : MonoBehaviour, IPointerDownHandler
{
    [SerializeField] private SpriteRenderer[] _partsFace;

    public void OnPointerDown(PointerEventData eventData)
    {
        SoundManager.Instance.PlaySFX("Tap");
        ClearMakeup();
    }

    private void ClearMakeup()
    {
        foreach (var makeup in _partsFace)
        {
            makeup.sprite = null;
        }
    }
}
