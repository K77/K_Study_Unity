using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TestStart1 : MonoBehaviour
{
    private void Awake()
    {
        Application.targetFrameRate = 30;
        Debug.Log("1 Awake");    
    }

    // Start is called before the first frame update
    void Start()
    {
        float timeNow = Time.realtimeSinceStartup;
        Debug.Log("1 Start:"+timeNow);
        
    }

    // Update is called once per frame
    void LateUpdate()
    {
        var s2 = gameObject.GetComponent<TestStart2>();
        if (s2 == null)
        {
            float timeNow = Time.realtimeSinceStartup;
            this.gameObject.AddComponent<TestStart2>();
            Debug.Log("1 add 2:"+timeNow);
        }
    }
}
