using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class ClickDragController : SingleMono<ClickDragController>
{
    private bool _isDragging;
    private Camera _camera;
    private readonly List<Action<Vector2>> _onDragAction = new();
    private readonly List<Action<RaycastHit>> _onClickAction = new();

    public void Init(GameObject gameObject)
    {
        MgrInput.Get(gameObject).onBeginDrag = baseEventData => { _isDragging = true; };

        MgrInput.Get(gameObject).onEndDrag = baseEventData => { _isDragging = false; };

        MgrInput.Get(gameObject).onClick = baseEventData =>
        {
            if (_isDragging)
            {
                return;
            }
            
            var camera = GetCamera();

            if (camera == null)
            {
                return;
            }

            Ray ray;
#if UNITY_EDITOR
            ray = camera.ScreenPointToRay(Input.mousePosition);
#else
            Debug.Log("TestHandleDragClick onClick");
            if (Input.touchCount == 1)
            {
                ray = camera.ScreenPointToRay(Input.touches[0].position);
                Debug.Log("TestHandleDragClick onClick Input.touchCount == 1");
            }
            else
            {
                return;
            }
#endif
            if (Physics.Raycast(ray, out RaycastHit hit, Mathf.Infinity, LayerMask.GetMask("User")))
            {
                //Debug.Log(hit.transform.name);
            }
            
            foreach (var clickAction in _onClickAction)
            {
                clickAction?.Invoke(hit);
            }
        };

        MgrInput.Get(gameObject).onDrag = baseEventData =>
        {
            if (baseEventData is PointerEventData eventData)
            {
                foreach (var dragAction in _onDragAction)
                {
                    dragAction?.Invoke(eventData.delta);
                }
            }
        };
    }
    
    public void AddOnClickListener(Action<RaycastHit> action)
    {
        if (!_onClickAction.Contains(action))
        {
            _onClickAction.Add(action);
        }
    }

    public void RemoveOnClickListener(Action<RaycastHit> action)
    {
        _onClickAction.Remove(action);
    }

    public void AddOnDragListener(Action<Vector2> action)
    {
        if (!_onDragAction.Contains(action))
        {
            _onDragAction.Add(action);
        }
    }

    public void RemoveOnDragListener(Action<Vector2> action)
    {
        _onDragAction.Remove(action);
    }

    private Camera GetCamera()
    {
        if (_camera == null)
        {
            _camera = GameObject.Find("Root/Cameras/RoleHeadCenter/CameraMain").GetComponent<Camera>();
        }

        return _camera;
    }
}