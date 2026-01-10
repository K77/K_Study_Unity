using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ItemJigsaw : MonoBehaviour, IDragHandler,IBeginDragHandler,IEndDragHandler
{
    // Start is called before the first frame update
    [SerializeField]private GameObject btn;

    [SerializeField]private Text txt;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public int x { get; private set; }
    public int y{ get; private set; }
    public void init(int x, int y)
    {
        this.x = x;this.y = y;
        transform.localScale = Vector3.one * 1f / MgrJigsaw.CountRow;
        txt.text = (y * MgrJigsaw.CountRow + x)+"";
        // tmp = GameObject.Instantiate(btn,btn.transform.parent);
        (gameObject.transform as RectTransform).anchoredPosition = 
            Vector2.right * (x+0.5f) * 960/MgrJigsaw.CountRow + Vector2.up * (y+0.5f) * 960/MgrJigsaw.CountRow; 
    }

    public void OnDrag(PointerEventData eventData)
    {
        (gameObject.transform as RectTransform).anchoredPosition += eventData.delta;//*2;
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        // throw new System.NotImplementedException();
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        // throw new System.NotImplementedException();
    }
}
