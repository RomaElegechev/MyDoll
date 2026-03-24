using PrimeTween;
using UnityEngine;
using UnityEngine.EventSystems;

public enum TypeClothes { Hat, Hair, Face, Tors, Legs, Boots}
public enum ClothesState {Idle, Dragging, Returning}

public class ClothesItem : MonoBehaviour, IDragHandler, IEndDragHandler, IPointerDownHandler
{
    [SerializeField] private Collider2D _collider;
    [SerializeField] private TypeClothes _type;
    [SerializeField] private Vector3 _dragOffset;

    private Sprite _sprite;

    public TypeClothes Type => _type;
    public Sprite Sprite => _sprite;

    private ClothesState _currentState = ClothesState.Idle;
    private Vector3 _originalPosition;

    private void Awake()
    {
        _sprite = GetComponent<SpriteRenderer>().sprite;
        _originalPosition = transform.localPosition;
    }

    public void ReturnPosition()
    {
        gameObject.SetActive(true);
        _currentState = ClothesState.Returning;
        Tween.LocalPosition(transform, _originalPosition, 0.5f, Ease.OutBack)
            .OnComplete(() => _currentState = ClothesState.Idle);
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        SoundManager.Instance.PlaySFX("Clothes");
        if (_currentState == ClothesState.Returning) return;

        _currentState = ClothesState.Dragging;
        transform.localPosition = GameManager.Instance.GetPointerWorldPosition() + _dragOffset;
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (_currentState == ClothesState.Dragging)
        {
            transform.localPosition = GameManager.Instance.GetPointerWorldPosition() + _dragOffset;
        }
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        SoundManager.Instance.PlaySFX("Tap");
        if (_collider.OverlapPoint(GameManager.Instance.GetPointerWorldPosition()))
        {
            gameObject.SetActive(false);
            GameManager.Instance.SetClothesSprite(this);
        }
        else
        {
            _currentState = ClothesState.Returning;
            Tween.LocalPosition(transform, _originalPosition, 0.5f, Ease.OutBack)
                .OnComplete(() => _currentState = ClothesState.Idle);
        }
    }
}
