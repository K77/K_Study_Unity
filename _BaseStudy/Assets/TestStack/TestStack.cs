using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System;

public class TestStack : MonoBehaviour {
	public List<string> strList = new List<string>();
	[SerializeField]
	public Stack<List<string>> stack = new Stack<List<string>>();
	// Use this for initialization
	void Start () {
		strList.Add ("aaaa");
		strList.Add ("bbbb");
		strList.Add ("cccc");
		stack.Push (strList);
		strList = new List<string> ();
		strList.Add ("dddd");
		strList.Add ("eeee");
		strList.Add ("ffff");
		stack.Push (strList);
		Debug.Log (stack.Count);
	}
	
	// Update is called once per frame
	void Update () {
	
	}
}
