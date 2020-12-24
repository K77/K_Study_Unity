using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class UIRoom : MonoBehaviour,IDragHandler
{
    public Transform _camera;
    public Transform _room;
    public Transform _wall;
    
    public Slider _Slider;
    public Button ButtonIn;
    public Button ButtonOut;

    private Vector3 pos0;
    private Quaternion rot0;

    // Start is called before the first frame update
    void Start()
    {
        Input.multiTouchEnabled = false;
        pos0 = _camera.position;
        rot0 = _camera.rotation;
        
        ButtonIn.onClick.AddListener(() => { 
            _camera.localPosition = new Vector3();_camera.rotation = new Quaternion();
            _wall.gameObject.SetActive(true);
            _Slider.gameObject.SetActive(false);
        });
        ButtonOut.onClick.AddListener(() =>
        {
            _camera.position = pos0;_camera.rotation = rot0;
            _wall.gameObject.SetActive(false);
            _Slider.gameObject.SetActive(true);
        });
        _Slider.onValueChanged.AddListener((value) => { _room.localScale = Vector3.one * value;});
    }
    public void OnDrag(PointerEventData eventData)
    {
        if (eventData.clickCount == 1)
        {
            Debug.Log("eventData.delta.y: "+eventData.delta.y);
            _room.Rotate(new Vector3(0,eventData.delta.x/10f,0));
        }
    
        return;
    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
