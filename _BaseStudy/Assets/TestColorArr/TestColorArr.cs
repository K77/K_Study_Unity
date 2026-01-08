using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TestColorArr : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnGUI()
    {
        if (GUI.Button(new Rect(10,10,500,500),"newByte" ))
        {
            var arr = new Int16[64 * 1000*1000];
        }
        
        if (GUI.Button(new Rect(800,10,500,500),"newColor" ))
        {
            var arr = new Color[20*1000];
        }

        if (GUI.Button(new Rect(10,810,500,500),"release" ))
       {
           GC.Collect();    
//           GC.GetGeneration()
       }
    }
}
