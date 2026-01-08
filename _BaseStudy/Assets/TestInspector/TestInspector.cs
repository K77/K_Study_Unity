using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class TestInspector : MonoBehaviour {
	public List<ListElementBase> listEle = new List<ListElementBase> ();
	public List<string> listStr = new List<string> ();
  	// Use this for initialization
	void Start () {
		listEle.Add (new ListElement ("aaa"));
		listEle.Add (new ListElement ("bbb"));
		listEle.Add (new ListElement ("ccc"));

		listStr.Add ("aaa");
		listStr.Add ("bbb");
		listStr.Add ("ccc");
	}
	
	// Update is called once per frame
	void Update () {
	
	}
}
