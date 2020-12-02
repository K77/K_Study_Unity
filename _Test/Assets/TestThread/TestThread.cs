using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;

public class TestThread : MonoBehaviour
{
    private Thread _thread;
    private ManualResetEvent _semEvent;
    // Start is called before the first frame update
    void Start()
    {
        _semEvent = new ManualResetEvent(false);
        Debug.Log(Thread.CurrentThread.ToString());
        _thread = new Thread(threadFunc);
        _thread.Start();
        _thread.Name = "~~~~~~~~~~~";
        _semEvent.Reset();
    }

    void threadFunc()
    {
        while (true)
        {
            Thread.Sleep(1000);
            _semEvent.WaitOne();
            Debug.Log(Thread.CurrentThread.ToString());
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnGUI()
    {
        if (GUI.Button(new Rect(20, 20, 80, 44), "start"))
        {
            _semEvent.Reset();
        }
        if (GUI.Button(new Rect(20, 100, 80, 44), "start"))
        {
            _semEvent.Set();
        }
    }
}
