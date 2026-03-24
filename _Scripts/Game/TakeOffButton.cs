using UnityEngine;
using UnityEngine.EventSystems;

public class TakeOffButton : MonoBehaviour, IPointerDownHandler
{
    public void OnPointerDown(PointerEventData eventData)
    {
        SoundManager.Instance.PlaySFX("ViewChange");
        GameManager.Instance.TakeOffClothes();
    }
}
