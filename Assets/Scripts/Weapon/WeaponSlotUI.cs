using System.Reflection;
using TMPro;
using TMPro.EditorUtilities;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class WeaponSlotUI : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler, IDropHandler
{
    [SerializeField] private Image _backGround;
    [SerializeField] private Image _icon;
    [SerializeField] private TextMeshProUGUI _nameText;
    [SerializeField] private TextMeshProUGUI _qualityText;

    private Image _dragIcon;
    private bool _isDragging;

    private Color _initColor;
    private int _index;
    private WeaponInventory _inventory;

    public void Init(int index, WeaponInventory inventory, Image dragIcon)
    {
        _index = index;
        _inventory = inventory;
        _dragIcon = dragIcon;
        _inventory.OnSlotChanged += OnSlotChanged;
        _initColor = _backGround.color;
        Refresh();
    }

    void OnDestroy()
    {
        if (_inventory != null)
        {
            _inventory.OnSlotChanged -= OnSlotChanged;
        }
    }

    void OnSlotChanged(int i)
    {
        if (i == _index)
        {
            Refresh();
        }
    }

    void Refresh()
    {
        var weapon = _inventory.Get(_index);
        _icon.enabled = weapon != null;

        if (weapon == null)
        {
            _nameText.text = "";
            _qualityText.text = "";
            _backGround.color = _initColor;
            _icon.sprite = null;
            return;
        }

        _backGround.color = weapon.color;
        _icon.sprite = weapon.icon;
        _nameText.text = weapon.WeaponName;
        _qualityText.text = weapon.Quality.ToString();
    }

    private void MoveDragIcon(PointerEventData e)
    {
        if (RectTransformUtility.ScreenPointToWorldPointInRectangle(
                _dragIcon.rectTransform, e.position, e.pressEventCamera, out Vector3 worldPos))
        {
            _dragIcon.rectTransform.position = worldPos;
        }
    }

    public void OnDrop(PointerEventData e)
    {
        var from = e.pointerDrag != null ? e.pointerDrag.GetComponent<WeaponSlotUI>() : null;
        if (from != null)
            _inventory.TryMoveOrMerge(from._index, _index);
    }

    public void OnBeginDrag(PointerEventData e)
    {
        var weapon = _inventory.Get(_index);
        if (weapon == null) return;

        _isDragging = true;
        _dragIcon.sprite = weapon.icon;
        _dragIcon.color = weapon.color;
        _dragIcon.rectTransform.sizeDelta = _icon.rectTransform.rect.size;
        _dragIcon.transform.position = e.position;
        _dragIcon.transform.SetAsLastSibling();
        _dragIcon.gameObject.SetActive(true);

        _icon.color = new Color(1f, 1f, 1f, 0.4f);
    }
    public void OnDrag(PointerEventData e)
    {
        if (!_isDragging) return;
        _dragIcon.transform.position = e.position;
        MoveDragIcon(e);
    }
    public void OnEndDrag(PointerEventData e)
    {
        if (!_isDragging) return;

        _isDragging = false;
        _dragIcon.gameObject.SetActive(false);
        _icon.color = new Color(1f, 1f, 1f, 1f);
        Refresh();
    }
}
