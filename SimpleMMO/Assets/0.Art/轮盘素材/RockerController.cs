using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;


public class RockerController : MonoBehaviour,IPointerDownHandler,IPointerUpHandler,IDragHandler
{
    public void OnDrag(PointerEventData eventData)
    {
        // RectTransformUtility.ScreenPointToLocalPointInRectangle(
        //     yaoGanBGPos, eventData.position, eventData.enterEventCamera, out outPos
        //     );
        // float S = Vector2.Distance(Vector2.zero, outPos);
        // if (S > R)
        // {
        //     outPos = outPos.normalized * R;
        // }

        // yaoGanLight.transform.up = outPos.normalized;
        yaoGanPos.anchoredPosition += eventData.delta;
        Main.GetIns().playerCtr.moveOrStop(yaoGanPos.anchoredPosition);
    }


    public void OnPointerDown(PointerEventData eventData)
    {
      //   Debug.Log("Rocker OnPointerDown!!!");
      //
      // Debug.Log("OnPointerDown");
      //   RectTransformUtility.ScreenPointToLocalPointInRectangle(
      //       transform as RectTransform, eventData.pressPosition, eventData.enterEventCamera, out outPos
      //       );
      //  
      //   yaoGanBGPos.localPosition = outPos;
      //   outPos = Vector2.zero;
      //
    }
    bool dragOver;
    public void OnEnable()
    {
        dragOver = true;
 
    }
    bool isSetactive;
    public void OnDisable()
    {

        outPos = Vector2.zero;
        yaoGanPos.localPosition = outPos;
      
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        // Debug.Log("Rocker OnPointerUp!!!");

       outPos = Vector2.zero;
        yaoGanPos.localPosition = outPos;
        Main.GetIns().playerCtr.moveOrStop(outPos);

        // if (Screen.width > Screen.height)
        // {
        //     yaoGanBGPos.anchoredPosition = new Vector2(290, 215);
        // }
        // else
        // {
        //     yaoGanBGPos.anchoredPosition = new Vector2(547, 244);
        // }
        // yaoGanLight.localRotation = Quaternion.identity;
    }
    private RectTransform yaoGanPos;
    private RectTransform yaoGanBGPos;
    private RectTransform yaoGanLight;
    public float R;//半径
    public Vector2 outPos;
    // Start is called before the first frame update
    void Start()
    {
    Debug.Log("Rocker init!!!");
        yaoGanPos = transform.GetChild(0).GetChild(0) as RectTransform;
        yaoGanBGPos = transform.GetChild(0) as RectTransform;
        yaoGanLight= transform.GetChild(0).GetChild(1) as RectTransform;
        Debug.Log("Rocker inited!!!");

    }

  
}
