using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class UIRoom : MonoBehaviour,IDragHandler
{
    public Transform _camera;

    public Transform _room;
    // Start is called before the first frame update
    void Start()
    {
        Input.multiTouchEnabled = false;
    }
    public void OnDrag(PointerEventData eventData)
    {
        if (eventData.clickCount == 1)
        {
            //Debug.Log("eventData.delta.y: "+eventData.delta.y);
            _room.Rotate(new Vector3(0,eventData.delta.x/10f,0));
        }
    
        return;
    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
