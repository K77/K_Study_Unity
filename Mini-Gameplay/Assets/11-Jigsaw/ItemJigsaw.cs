using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ItemJigsaw : MonoBehaviour, IDragHandler,IBeginDragHandler,IEndDragHandler
{

    [SerializeField, SetProperty("TargetPos")]
    private Vector2Int targetPos;
    public Vector2Int TargetPos { get { return targetPos; } private set { targetPos = value; } }

    [SerializeField, SetProperty("CurPos")]
    private Vector2Int curPos;
    public Vector2Int CurPos { get { return curPos; } private set { curPos = value; } }
    private RawImage _image;
    [SerializeField] private _MgrJigsaw _mgrJigsaw;

    public void init(Vector2Int pos)
    {
        _mgrJigsaw = FindObjectOfType<_MgrJigsaw>();
        targetPos = pos;
        float scale = 1f / _MgrJigsaw.CountRow;
        transform.localScale = Vector3.one * scale;
        SetPos(pos);
        _image = GetComponent<RawImage>();
        _image.uvRect = new Rect(pos.x*scale,pos.y*scale,scale,scale);
    }

    public void SetPos(Vector2Int pos,bool move = false)
    {
        curPos = pos;
        
        (gameObject.transform as RectTransform).anchoredPosition = 
            (Vector2.right * (pos.x+0.5f) + Vector2.up * (pos.y+0.5f)) * _mgrJigsaw.containerSize/_MgrJigsaw.CountRow; 
            // Vector2.right * (pos.x+0.5f) * _mgrJigsaw.containerSize/MgrJigsaw.CountRow + Vector2.up * (pos.y+0.5f) * _mgrJigsaw.containerSize/MgrJigsaw.CountRow; 
    }
    
    public void OnDrag(PointerEventData eventData)
    {
        // Debug.Log("drag pos:"+GetComponent<RectTransform>().anchoredPosition);
        (gameObject.transform as RectTransform).anchoredPosition += eventData.delta;//*2;
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        // throw new System.NotImplementedException();
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        _mgrJigsaw.OnEndDrag(this);
        // throw new System.NotImplementedException();
    }
}
