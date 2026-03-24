using UnityEngine;
using UnityEngine.EventSystems;

[RequireComponent(typeof(SpriteRenderer))]
public class MakeupPanelButton : MonoBehaviour, IPointerDownHandler
{
    public static MakeupPanelButton currentActiveButton;

    [SerializeField] private GameObject _makeupPanel;
    [SerializeField] private GameObject[] _otherPanels;

    [SerializeField] private Sprite _activeSprite;
    [SerializeField] private Sprite _inactiveSprite;

    [SerializeField] private bool _isActive = false;

    private SpriteRenderer _spriteRenderer;

    private void Awake()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();

        if (_isActive) currentActiveButton = this;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        SoundManager.Instance.PlaySFX("ViewChange");
        _makeupPanel.SetActive(true);

        foreach (var panel in _otherPanels)
        {
            panel.gameObject.SetActive(false);
        }

        UpgradeButtonSprites();
    }

    private void UpgradeButtonSprites()
    {
        if (currentActiveButton != null && currentActiveButton != this)
        {
            currentActiveButton.SetSprite(currentActiveButton._inactiveSprite);
        }

        SetSprite(_activeSprite);
        currentActiveButton = this;
    }

    private void SetSprite(Sprite Sprite)
    {
        _spriteRenderer.sprite = Sprite;
    }
}
