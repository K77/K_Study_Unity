using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TestStart2 : MonoBehaviour
{
    private void Awake()
    {
        Debug.Log("2 Awake");
    }
    // Start is called before the first frame update
    void Start()
    {
        float timeNow = Time.realtimeSinceStartup;
        Debug.Log("2 Start:"+timeNow);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
