using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TestCoroutines : MonoBehaviour
{
    static public int frameCount = 0;
    // Start is called before the first frame update
    void Start()
    {
//        StartCoroutine(testCorout0());
    }

    private void Awake()
    {
        Application.targetFrameRate = 60;
    }

    IEnumerator testCorout0()
    {
        Debug.Log("000~~~~~~~~~frameCount: "+frameCount);
//        StartCoroutine(testCorout1());
        yield return null;
        Debug.Log("000~~~~~~~~~frameCount: "+frameCount);
        yield return null;
        Debug.Log("000~~~~~~~~~frameCount: "+frameCount);
    }
    IEnumerator testCorout1()
    {
        Debug.Log("111~~~~~~~~~frameCount: "+frameCount);
        yield return null;
        Debug.Log("111~~~~~~~~~frameCount: "+frameCount);
        yield return null;
        Debug.Log("111~~~~~~~~~frameCount: "+frameCount);
    }
    // Update is called once per frame
    void Update()
    {
        frameCount++;
        if(frameCount<10)
            Debug.Log(Time.deltaTime);
    }
}

public class Corout : IEnumerator
{
    public bool MoveNext()
    {
        throw new System.NotImplementedException();
    }

    public void Reset()
    {
        throw new System.NotImplementedException();
    }

    public object Current { get; }
}