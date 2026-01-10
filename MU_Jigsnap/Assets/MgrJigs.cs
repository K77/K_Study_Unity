using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class MgrJigs : MonoBehaviour,IDragHandler,IEndDragHandler,IBeginDragHandler
{

    public const int CountRow = 4;

    // [SerializeField]private GameObject btn;
    [SerializeField]private ItemJig jig;

    // [SerializeField]private Text txt;
    // Start is called before the first frame update
    void Start()
    {
        initJigs();
    }

    private void initJigs()
    {
        ItemJig tmp;
        // btn.transform.localScale = Vector3.one * 1f / CountRow;
        for (int i = 0; i < CountRow; i++)
        {
            for (int j = 0; j < CountRow; j++)
            {
                tmp = GameObject.Instantiate(jig,jig.transform.parent);
                tmp.init(j,i);
            }
        }
        jig.gameObject.SetActive(false);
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

    public void OnEndDrag(PointerEventData eventData)
    {
        throw new System.NotImplementedException();
    }


}
