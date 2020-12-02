using UnityEngine;
using System.Collections;

public class TestComponet : MonoBehaviour {

	// Use this for initialization
	void Start () {
//		new NewComponent ();
		gameObject.AddComponent<NewComponent> ();
	}
	
	// Update is called once per frame
	void Update () {
	
	}
}
