using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Serialization;
using UnityEngine.UI;

public class TestTextPro : MonoBehaviour,IDragHandler
{
    private RectTransform _rectTransform;
    public Canvas canvasText0;
//    public Canvas canvasText1;
//    public Canvas canvasText2;
//    public Canvas canvasText3;
    public Text textTmp;
    // Start is called before the first frame update
    void Start()
    {
        int aaa = 33;
//        _rectTransform = transform as RectTransform;
//        for (int i = 0; i < aaa; i++)
//        {
//            for (int j = 0; j < aaa; j++)
//            {
//                var txt = GameObject.Instantiate(textTmp,canvasText0.transform);
//                (txt.transform as RectTransform).anchoredPosition = new Vector2(2048/aaa*i,2048/aaa*j);
//            }
//        }

        var listCanvas = new List<Canvas>();
        listCanvas.Add(canvasText0);
        listCanvas.Add(GameObject.Instantiate(canvasText0,canvasText0.transform.parent));
        listCanvas.Add(GameObject.Instantiate(canvasText0,canvasText0.transform.parent));
        listCanvas.Add(GameObject.Instantiate(canvasText0,canvasText0.transform.parent));
        listCanvas.Add(GameObject.Instantiate(canvasText0,canvasText0.transform.parent));
        listCanvas.Add(GameObject.Instantiate(canvasText0,canvasText0.transform.parent));
        listCanvas.Add(GameObject.Instantiate(canvasText0,canvasText0.transform.parent));
        listCanvas.Add(GameObject.Instantiate(canvasText0,canvasText0.transform.parent));
        listCanvas.Add(GameObject.Instantiate(canvasText0,canvasText0.transform.parent));
        int bbb = aaa / 3;
        _rectTransform = transform as RectTransform;
        var trans = canvasText0.transform;
        for (int i = 0; i < aaa; i++)
        {
            for (int j = 0; j < aaa; j++)
            {
                int a = Mathf.FloorToInt(i / bbb);
                int b = Mathf.FloorToInt(j / bbb);

                trans = listCanvas[a * 3 + b].transform;

                var txt = GameObject.Instantiate(textTmp,trans);
                (txt.transform as RectTransform).anchoredPosition = new Vector2(2048/aaa*i,2048/aaa*j);
            }
        }
        textTmp.SetActive(false);
    }

    // Update is called once per frame
    void Update () {
        //Zoom out
        if (Input.GetAxis("Mouse ScrollWheel") < 0)
        {
            if (this.transform.localScale.x>0.1f)
            {
                this.transform.localScale /= 1.05f;
            }
            
        }
        //Zoom in
        if (Input.GetAxis("Mouse ScrollWheel") > 0)
        {
            if (this.transform.localScale.x<1)
            this.transform.localScale *= 1.05f;
        }
        
        
    }

    public void OnDrag(PointerEventData eventData)
    {
        _rectTransform.anchoredPosition = _rectTransform.anchoredPosition+eventData.delta;
        
        if (Input.touchCount == 1)
        {
            
        }
        else if (Input.touchCount == 2)
        {
            
        }
    }
}
