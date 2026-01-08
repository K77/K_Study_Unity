using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class TestType : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    } 

    string testType<T>()
    {
        Type type = typeof(T);
        int i = 0;
        switch (i) {
            case int j when type == typeof(int):
                return "int";
            default:
                return "default";
        }
        return null;

    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
