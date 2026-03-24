using UnityEngine;
using UnityEngine.EventSystems;

public enum MakeupType { Cream, Blush, Eyeshadow, Lipstick, Brush }

public enum ToolType { BrushWithPalette, ReadyProduct }

public class MakeupItem : MonoBehaviour, IPointerClickHandler
{
    [SerializeField] private MakeupType _type;
    [SerializeField] private ToolType _toolType;

    [SerializeField] private Vector3 _handLocalPosition;
    [SerializeField] private Vector3 _handLocalRotation;
    [SerializeField] private Vector3 _handLocalScale;

    [SerializeField] private SpriteRenderer _resultSpriteRenderer;
    [SerializeField] private Sprite _resultSprite;

    [SerializeField] private MakeupItem _brush;
    [SerializeField] private SpriteRenderer _tipRenderer;
    [SerializeField] private Color _tipColor;
    [SerializeField] private Vector3 _brushRotation;
    [SerializeField] private Vector3 _paletteOffset;

    public Vector3 OriginalPosition => _originalPostion;
    public MakeupType Type => _type;
    public ToolType ToolType => _toolType;
    public MakeupItem Brush => _brush;
    public Vector3 BrushRotation => _brushRotation;
    public Vector3 PaletteOffset => _paletteOffset;

    private Transform _originalParent;
    private Vector3 _originalPostion;
    private Quaternion  _originalRotation;
    private Vector3 _originalScale;

    private void Start()
    {
        _originalParent = transform.parent;
        _originalPostion = transform.position;
        _originalRotation = transform.rotation;
        _originalScale = transform.localScale;
    }

    public void StartDragging(Transform hand)
    {
        transform.SetParent(hand);
        transform.localPosition = _handLocalPosition;
        transform.localRotation = Quaternion.Euler(_handLocalRotation);
        transform.localScale = _handLocalScale;
    }

    public void StopDragging()
    {
        transform.SetParent(_originalParent);
        transform.position = _originalPostion;
        transform.rotation = _originalRotation;
        transform.localScale = _originalScale;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        SoundManager.Instance.PlaySFX("Tap");
        if (_type != MakeupType.Brush) GameManager.Instance.StartTakeItem(this);
    }

    public void SetTipColor() => _tipRenderer.color = _tipColor;
    public void ResetTipColor() => _tipRenderer.color = new Color(1, 1, 1, 0.2f);
    public void OnApply() => _resultSpriteRenderer.sprite = _resultSprite;
}
