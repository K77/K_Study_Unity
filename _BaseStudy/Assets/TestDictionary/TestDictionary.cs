using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class TestDictionary : MonoBehaviour {

	// Use this for initialization
	void Start () {
		Dictionary<string, string> dic = new Dictionary<string, string>();  
		dic.Add("aaa", "123");  
		dic.Add("bbb", "456");  
		dic.Add("ccc", "789");  
		dic.Add("ddd", "321");  

		string outStr = "999";  
		Debug.Log("dic.TryGetValue(\"ttt\", out outStr)"+dic.TryGetValue("ttt", out outStr));  
		Debug.Log("dic.TryGetValue(\"aaa\", out outStr)"+dic.TryGetValue("aaa", out outStr));  
	}
	
	// Update is called once per frame
	void Update () {
	
	}
}
