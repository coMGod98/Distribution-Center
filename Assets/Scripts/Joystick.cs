using UnityEngine;
using UnityEngine.EventSystems;

public class Joystick : MonoBehaviour, IDragHandler, IPointerDownHandler, IPointerUpHandler
{
    [SerializeField] private RectTransform _root;
    [SerializeField] private RectTransform _handle;
    private float _handleRange = 50f;

    private Vector2 _startPos;
    private Vector2 _endPos;
    private Vector2 _inputDir;

    public Vector2 InputDirection => _inputDir;
    
    public void OnPointerDown(PointerEventData eventData)
    {
        _root.gameObject.SetActive(true);
        _root.position = eventData.position;
        _handle.anchoredPosition = Vector2.zero;
        _startPos = eventData.position;
        _endPos = eventData.position;
    }

    public void OnDrag(PointerEventData eventData)
    {
        _endPos = eventData.position;
        Vector2 delta = _endPos - _startPos;
        Vector2 clamped = Vector2.ClampMagnitude(delta, _handleRange);

        _handle.anchoredPosition = clamped;
        _inputDir = clamped / _handleRange;
    }
    
    public void OnPointerUp(PointerEventData eventData)
    {
        _root.gameObject.SetActive(false);
        _inputDir = Vector2.zero;
    }
}
