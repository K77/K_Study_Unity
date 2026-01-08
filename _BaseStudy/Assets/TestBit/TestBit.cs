using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TestBit : MonoBehaviour {

	// Use this for initialization
	void Start () {
		int dist = 0;
		int result = 15;

		while (result != 0)
		{
			++dist;
			result &= result - 1;
			Debug.Log(result);
		}
		Debug.Log( dist);
	}
	
	// Update is called once per frame
	void Update () {
		
	}
}
