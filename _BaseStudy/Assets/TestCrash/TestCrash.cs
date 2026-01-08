using System;
using System.Collections;
using System.Collections.Generic;
//using FlurrySDK;
using UnityEngine;
using UnityEngine.UI;

public class TestCrash : MonoBehaviour
{
    private string FLURRY_API_KEY = "MFKTCGWQFTKGTK7M97MS";
    
    List<_BaseCrash> _listCrash = new List<_BaseCrash>();
    public Canvas _canvasRoot;
    public GameObject btnTemp;
    // Start is called before the first frame update
    void Start()
    {
//        new Flurry.Builder()
//            .WithLogLevel(Flurry.LogLevel.VERBOSE)
//            .Build(FLURRY_API_KEY);
//        
//        _listCrash.Add(gameObject.AddComponent<TestCrashMem>());
//        _listCrash.Add(gameObject.AddComponent<TestCrashMemMono>());
//
//        _listCrash.Add(gameObject.AddComponent<TestCrashBlit>());
//        
//        int i = 0;
//        foreach (var VARIABLE in _listCrash)
//        {
//            var btn = GameObject.Instantiate(btnTemp, _canvasRoot.transform);
//            btn.transform.Find("Text").gameObject.GetComponent<Text>().text = VARIABLE.GetType().ToString();
//            btn.GetComponent<RectTransform>().anchoredPosition = new Vector2(0,-i*100-20);
//            MgrInput.Get(btn).onClick = go => {VARIABLE.DoCrash(); };
//            i++;
//        }
    }

    private void OnApplicationFocus(bool hasFocus)
    {
        if (_listCrash.Count>0)
            _listCrash[0].DoCrash();
    }
}
