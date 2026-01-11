//核心玩法：
//拿起拼图，和目标位置拼图交换位置。
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Serialization;
using UnityEngine.UI;

public class _MgrJigsaw : MonoBehaviour//,IDragHandler,IEndDragHandler,IBeginDragHandler
{

    public const int CountRow = 4;

    // [SerializeField]private GameObject btn;
    [FormerlySerializedAs("jig")] [SerializeField]private ItemJigsaw templeteJig;
    [SerializeField]private RectTransform jigContainer;

    public float containerSize { get; private set; } = 960f;

    // [SerializeField]private Text txt;
    // Start is called before the first frame update
    void Start()
    {
        initJigs();
    }

    private List<ItemJigsaw> _list = new List<ItemJigsaw>();
    private void initJigs()
    {
        ItemJigsaw tmp;
        // btn.transform.localScale = Vector3.one * 1f / CountRow;
        for (int i = 0; i < CountRow; i++)
        {
            for (int j = 0; j < CountRow; j++)
            {
                tmp = GameObject.Instantiate(templeteJig,jigContainer);
                tmp.init(new Vector2Int(j,i));
                _list.Add(tmp);
            }
        }
        templeteJig.gameObject.SetActive(false);
    }


    // Update is called once per frame
    void Update()
    {
        
    }
    public void OnBeginDrag(PointerEventData eventData)
    {
        
        Debug.Log(eventData.position+""+(transform.parent as RectTransform).anchoredPosition);
    }
    
    public void OnDrag(PointerEventData eventData)
    {
        throw new System.NotImplementedException();
    }

    public void OnEndDrag(ItemJigsaw jigsaw)
    {
        Vector2Int pos = getPosByTrans(jigsaw.GetComponent<RectTransform>());
        // Debug.Log("end pos"+pos0);
        // Vector2Int pos = jigsaw.CurPos;
        foreach (var jig in _list)
        {
            if (jig == jigsaw)
                continue;
            if (pos == jig.CurPos)
            {
                jig.SetPos(jigsaw.CurPos);
                jigsaw.SetPos(pos);
                return;
            }
            jigsaw.SetPos(jigsaw.CurPos);
        }
    }


    private Vector2Int getPosByTrans(RectTransform transform)
    {
        return Vector2Int.FloorToInt(transform.anchoredPosition / (containerSize/CountRow));
    }
}
