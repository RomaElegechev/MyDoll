using UnityEngine;
using UnityEngine.EventSystems;

public enum TypeNextButton { Next, Previous }

public class NextButton : MonoBehaviour, IPointerDownHandler
{
    [SerializeField] private TypeNextButton _type;

    public void OnPointerDown(PointerEventData eventData)
    {
        SoundManager.Instance.PlaySFX("ViewChange");
        GameManager.Instance.ChangeStepMakeup(_type);
    }
}
