using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;

public class AgainButton : MonoBehaviour, IPointerDownHandler
{
    public void OnPointerDown(PointerEventData eventData)
    {
        SoundManager.Instance.PlaySFX("ViewChange");
        SceneManager.LoadScene("Game");
    }
}
