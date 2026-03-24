using UnityEngine;
using UnityEngine.EventSystems;

public class PanelButton : MonoBehaviour, IPointerDownHandler
{
    [SerializeField] private int _setIndex;

    public void OnPointerDown(PointerEventData eventData)
    {
        SoundManager.Instance.PlaySFX("ViewChange");
        GameManager.Instance.SetActivePanel(_setIndex);
    }
}
