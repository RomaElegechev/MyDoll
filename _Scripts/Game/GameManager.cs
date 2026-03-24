using PrimeTween;
using System.Collections;
using TMPro;
using UnityEngine;

public enum ControllerState { Idle, Taking, Holding, Dragging, Applying, Returning }

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public ControllerState CurrentState { get; private set; } = ControllerState.Idle;

    [Header("Hand")]
    [SerializeField] private GameObject _hand;
    [SerializeField] private Vector3 _handOffset;
    [SerializeField] private Vector3 _handPaletteOffset;
    [SerializeField] private Transform _handCenterPosition;
    [Header("Parts clothes")]
    [SerializeField] private Transform _facePosition;
    [SerializeField] private Collider2D _faceZone;
    [SerializeField] private Collider2D _torsZone;
    [SerializeField] private Collider2D _legsZone;
    [SerializeField] private Collider2D _footZone;
    [SerializeField] private SpriteRenderer _hatSprite;
    [SerializeField] private SpriteRenderer _hairSprite;
    [SerializeField] private SpriteRenderer _faceSprite;
    [SerializeField] private SpriteRenderer _torsSprite;
    [SerializeField] private SpriteRenderer _legsSprite;
    [SerializeField] private SpriteRenderer _bootsSprite;
    [Header("MakeupUI")]
    [SerializeField] private Transform _character;
    [SerializeField] private Transform _leftShelf;
    [SerializeField] private Transform _rightShelf;
    [SerializeField] private Transform _bookPanel;
    [SerializeField] private Vector3 _characterClothesOffset;
    [SerializeField] private Vector3 _characterClothesScale;
    [SerializeField] private Vector3 _leftShelfOffset;
    [SerializeField] private Vector3 _rightShelfOffset;
    [SerializeField] private Vector3 _bookOffset;
    [Header("ClothesUI")]
    [SerializeField] private GameObject _characterClothes;
    [SerializeField] private Transform _clothesPanel;
    [SerializeField] private Transform _takeOffButton;
    [SerializeField] private Vector3 _clothesOffset;
    [SerializeField] private Vector3 _takeOffButtonOffset;
    [SerializeField] private GameObject[] _panels;
    [Header("SellingUI")]
    [SerializeField] private GameObject _nextButton;
    [SerializeField] private Transform _sellingPanel;
    [SerializeField] private Vector3 _sellingPanelOffset;
    [SerializeField] private Vector3 _characterSellingOffset;
    [SerializeField] private Vector3 _characterSellingScale;
    [Header("Other")]
    [SerializeField] private TMP_Text _moneyText;

    private Vector3 _handOriginalPosition;

    private Vector3 _takeOffButtonOriginalPosition;

    private Vector3 _clothesPanelOriginalPosition;
    private ClothesItem _currentHatItem;
    private ClothesItem _currentHairItem;
    private ClothesItem _currentFaceItem;
    private ClothesItem _currentTorsItem;
    private ClothesItem _currentLegsItem;
    private ClothesItem _currentBootsItem;

    private MakeupItem _currentItem;

    private int _stepMakeup = 1;
    private bool _canNextStep = true;

    private int _money = 0;

    private void Awake()
    {
        _money = PlayerPrefs.GetInt("PlayerMoney");
        _moneyText.text = _money.ToString();

        Instance = this;
        PrimeTweenConfig.warnEndValueEqualsCurrent = false;
        PrimeTweenConfig.warnTweenOnDisabledTarget = false;

        _handOriginalPosition = _hand.transform.position;
        _takeOffButtonOriginalPosition = _takeOffButton.transform.localPosition;
        _clothesPanelOriginalPosition = _clothesPanel.transform.localPosition;

        SetActivePanel(0);
    }

    private void Start()
    {
        SoundManager.Instance.PlayMusic("Main", 0.3f);
    }

    private void Update()
    {
        if (Input.GetMouseButtonDown(0) && CurrentState == ControllerState.Holding) StartDragging();
        else if (Input.GetMouseButton(0) && CurrentState == ControllerState.Dragging) Dragging();
        else if (Input.GetMouseButtonUp(0) && CurrentState == ControllerState.Dragging) StartCoroutine(EndDragging());
    }

    public void StartTakeItem(MakeupItem item)
    {
        if (CurrentState != ControllerState.Taking && CurrentState != ControllerState.Returning)
        {
            _currentItem = item;
            StartCoroutine(TakeItemAnimation());
        }
    }

    public void ChangeStepMakeup(TypeNextButton type)
    {
        if (_stepMakeup == 2 && _canNextStep)
        {
            _canNextStep = false;
            _nextButton.gameObject.SetActive(false);

            Tween.LocalPosition(_takeOffButton, _takeOffButtonOriginalPosition, 0.5f, Ease.InBack);
            Tween.LocalPosition(_clothesPanel, _clothesPanelOriginalPosition, 0.5f, Ease.InBack);

            Tween.LocalPosition(_character, _characterSellingOffset, 0.75f);
            Tween.Scale(_character, _characterSellingScale, 0.75f)
                .OnComplete(() => {
                    _canNextStep = true;
                    SoundManager.Instance.PlaySFX("Selling");
                    Tween.LocalPosition(_sellingPanel, _sellingPanelOffset, 0.5f, Ease.OutBack);
                    _money += 100;
                    PlayerPrefs.SetInt("PlayerMoney", _money);
                    _moneyText.text = _money.ToString();
                    });

        }
        else if (type == TypeNextButton.Next && _stepMakeup < 2 && _canNextStep)
        {
            _canNextStep = false;
            _characterClothes.gameObject.SetActive(true);

            Tween.LocalPosition(_leftShelf, _leftShelfOffset, 0.5f, Ease.OutBack);
            Tween.LocalPosition(_rightShelf, _rightShelfOffset, 0.5f, Ease.OutBack);
            Tween.LocalPosition(_bookPanel, _bookOffset, 0.5f, Ease.OutBack);

            Tween.LocalPosition(_character, _characterClothesOffset, 0.75f);
            Tween.Scale(_character, _characterClothesScale, 0.75f)
                .OnComplete(() =>
                {
                    _canNextStep = true;
                    Tween.LocalPosition(_clothesPanel, _clothesOffset, 0.5f, Ease.OutBack);
                    Tween.LocalPosition(_takeOffButton, _takeOffButtonOffset, 0.5f, Ease.OutBack);
                });

            _stepMakeup++;
        }
    }

    public void SetClothesSprite(ClothesItem item)
    {
        switch (item.Type)
        {
            case TypeClothes.Hat:
                if (_currentHatItem != null) _currentHatItem.ReturnPosition(); 
                _currentHatItem = item;
                _hatSprite.sprite = item.Sprite;  
                break;
            case TypeClothes.Hair:
                if (_currentHairItem != null) _currentHairItem.ReturnPosition();
                _currentHairItem = item;
                _hairSprite.sprite = item.Sprite; 
                break;
            case TypeClothes.Face:
                if (_currentFaceItem != null) _currentFaceItem.ReturnPosition();
                _currentFaceItem = item;
                _faceSprite.sprite = item.Sprite;  
                break;
            case TypeClothes.Tors:
                if (_currentTorsItem != null) _currentTorsItem.ReturnPosition();
                _currentTorsItem = item;
                _torsSprite.sprite = item.Sprite;  
                break;
            case TypeClothes.Legs: 
                if (_currentLegsItem != null) _currentLegsItem.ReturnPosition();
                _currentLegsItem = item;
                _legsSprite.sprite = item.Sprite;  
                break;
            case TypeClothes.Boots:
                if (_currentBootsItem != null) _currentBootsItem.ReturnPosition();
                _currentBootsItem = item;
                _bootsSprite.sprite = item.Sprite;  
                break;
        }
    }

    public void TakeOffClothes()
    {
        _hatSprite.sprite = null;
        _hairSprite.sprite = null;
        _faceSprite.sprite = null;
        _torsSprite.sprite = null;
        _legsSprite.sprite = null;
        _bootsSprite.sprite = null;

        _currentHatItem?.ReturnPosition();
        _currentHairItem?.ReturnPosition();
        _currentFaceItem?.ReturnPosition();
        _currentTorsItem?.ReturnPosition();
        _currentLegsItem?.ReturnPosition();
        _currentBootsItem?.ReturnPosition();

        _currentHatItem = null;
        _currentHairItem = null;
        _currentFaceItem = null;
        _currentTorsItem = null;
        _currentLegsItem = null;
        _currentBootsItem = null;
    }

    public void SetActivePanel(int index)
    {
        foreach (var panel in _panels) panel.SetActive(false);
        _panels[index].SetActive(true);
    }

    private void StartDragging()
    {
        CurrentState = ControllerState.Dragging;

        SoundManager.Instance.PlaySFX("Tap");
        _hand.transform.position = GetPointerWorldPosition() + _handOffset;
    }

    private void Dragging()
    {
        _hand.transform.position = GetPointerWorldPosition() + _handOffset;
    }

    private IEnumerator EndDragging()
    {
        if (_faceZone.OverlapPoint(GetPointerWorldPosition()))
        {
            yield return Tween.Position(_hand.transform,
                _facePosition.position + _handOffset, 0.2f).ToYieldInstruction();

            if (_currentItem.Type == MakeupType.Cream) SoundManager.Instance.PlaySFX("Cream");
            else SoundManager.Instance.PlaySFX("Makeup");
            if (_currentItem.ToolType == ToolType.BrushWithPalette)
            {
                yield return Tween.Rotation(_currentItem.Brush.transform, Vector3.zero, 0.2f)
                    .ToYieldInstruction();
                yield return Tween.Rotation(_currentItem.Brush.transform, new Vector3(0, 0, 15), 0.2f,
                    cycles: 6, cycleMode: CycleMode.Yoyo).ToYieldInstruction();
                yield return Tween.Rotation(_currentItem.Brush.transform, new Vector3(0, 0, 180), 0.2f)
                    .ToYieldInstruction();
            }
            else
            {
                yield return Tween.Rotation(_currentItem.transform, new Vector3(0, 0, 5), 0.2f,
                    cycles: 8, cycleMode: CycleMode.Yoyo).ToYieldInstruction();
            }

            _currentItem.OnApply();
        }

        CurrentState = ControllerState.Returning;
        yield return Tween.Position(_hand.transform, _currentItem.OriginalPosition + _handOffset, 
            0.5f, Ease.OutBack).ToYieldInstruction();
        if (_currentItem.ToolType == ToolType.ReadyProduct) _currentItem.StopDragging();
        else
        {
            _currentItem.Brush.StopDragging();
            _currentItem.ResetTipColor();
        }
        yield return Tween.Position(_hand.transform, _handOriginalPosition, 1f, Ease.OutBack)
            .ToYieldInstruction();

        _currentItem = null;
        CurrentState = ControllerState.Idle;
    }

    private IEnumerator TakeItemAnimation()
    {
        CurrentState = ControllerState.Taking;

        if (_currentItem.ToolType == ToolType.BrushWithPalette)
        {
            yield return Tween.Position(_hand.transform, _currentItem.Brush.transform.position + _handOffset, 
                1f, Ease.InBack).ToYieldInstruction();
            SoundManager.Instance.PlaySFX("Brush");
            _currentItem.Brush.StartDragging(_hand.transform);
            yield return new WaitForSeconds(0.1f);

            yield return Tween.Position(_hand.transform, _currentItem.transform.position+_currentItem.PaletteOffset, 
                1f, Ease.InBack).ToYieldInstruction();

            Quaternion originalRotation = _currentItem.Brush.transform.rotation;
            Quaternion targetRotations = Quaternion.Euler(0, 0, _currentItem.BrushRotation.z);

            SoundManager.Instance.PlaySFX("Makeup");
            yield return Tween.Rotation(_currentItem.Brush.transform, targetRotations, 0.2f,
                cycles: 6, cycleMode: CycleMode.Yoyo).ToYieldInstruction();

            yield return Tween.Rotation(_currentItem.Brush.transform, originalRotation, 0.2f);
            _currentItem.SetTipColor();
            yield return new WaitForSeconds(0.1f);
        }
        else
        {
            yield return Tween.Position(_hand.transform, _currentItem.transform.position + _handOffset, 
                1f, Ease.InBack).ToYieldInstruction();
            _currentItem.StartDragging(_hand.transform);
            yield return new WaitForSeconds(0.1f);
        }

        yield return Tween.Position(_hand.transform, _handCenterPosition.position + _handOffset, 1f, Ease.OutBack)
            .ToYieldInstruction();
        CurrentState = ControllerState.Holding;
    }

    public Vector3 GetPointerWorldPosition()
    {
        Vector3 screenPos;

        if (Input.touchCount > 0) screenPos = Input.GetTouch(0).position;
        else screenPos = Input.mousePosition;

        Vector3 worldPos = Camera.main.ScreenToWorldPoint(screenPos);
        worldPos.z = 0;
        return worldPos;
    }
}
