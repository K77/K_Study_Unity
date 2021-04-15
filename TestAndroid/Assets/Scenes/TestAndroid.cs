using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TestAndroid : MonoBehaviour
{
    // Start is called before the first frame update
    protected static AndroidJavaClass Agent;
    void Start()
    {
        Agent = new AndroidJavaClass("com.kkk.android.BaseApplication");
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnGUI()
    {
        if (GUI.Button(new Rect(0,0,333,111), "click"))
        {
            Agent.CallStatic("HitPoint","AD_Reward",ToJavaHashMap(null));
        }
    }
    
    private static AndroidJavaObject ToJavaHashMap(Dictionary<string, string> dic)
    {
        var hashMap = new AndroidJavaObject("java.util.HashMap");
        if (dic == null)
        {
            hashMap.Call<AndroidJavaObject>("put", "kkk", "kkk");
        }
        else
        {
            foreach (var entry in dic)
            {
                hashMap.Call<AndroidJavaObject>("put", entry.Key, entry.Value);
            }
        }

        return hashMap;

    }
}