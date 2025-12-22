using UnityEngine;
using UnityEngine.EventSystems;

public class MgrInput : MonoBehaviour, IPointerClickHandler, IPointerDownHandler, IPointerEnterHandler,
    IPointerExitHandler, IPointerUpHandler, ISelectHandler, IUpdateSelectedHandler, IBeginDragHandler, IDragHandler,
    IEndDragHandler
{
    public delegate void VoidDelegate(BaseEventData go);

    public VoidDelegate onClick;
    public VoidDelegate onDown;
    public VoidDelegate onEnter;
    public VoidDelegate onExit;
    public VoidDelegate onUp;
    public VoidDelegate onSelect;
    public VoidDelegate onUpdateSelect;
    public VoidDelegate onBeginDrag;
    public VoidDelegate onEndDrag;
    public VoidDelegate onDrag;

    // private bool _isDragging;

    public static MgrInput Get(GameObject go)
    {
        var listener = go.GetComponent<MgrInput>();

        if (listener == null)
        {
            listener = go.AddComponent<MgrInput>();
        }

        return listener;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        // if (_isDragging)
        // {
        //     Debug.Log("OnPointerClick when dragging");
        //     return;
        // }

        //Debug.Log("OnPointerClick");

        onClick?.Invoke(eventData);
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        onDown?.Invoke(eventData);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        onEnter?.Invoke(eventData);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        onExit?.Invoke(eventData);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        onUp?.Invoke(eventData);
    }

    public void OnSelect(BaseEventData eventData)
    {
        onSelect?.Invoke(eventData);
    }

    public void OnUpdateSelected(BaseEventData eventData)
    {
        onUpdateSelect?.Invoke(eventData);
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        //Debug.Log("OnBeginDrag");
        
        // _isDragging = true;
        onBeginDrag?.Invoke(eventData);
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        //Debug.Log("OnEndDrag");
        // _isDragging = false;
        onEndDrag?.Invoke(eventData);
    }

    public void OnDrag(PointerEventData eventData)
    {
        // Debug.Log("OnDrag");
        onDrag?.Invoke(eventData);
    }
}