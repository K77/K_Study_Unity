using UnityEngine;
using System.Collections;
using System;

public class AddedComponent : MonoBehaviour {

	// Use this for initialization
	void Start () {
		this.gameObject.AddComponent (Type.GetType("NewBehaviourScript"));
	}
	
	// Update is called once per frame
	void Update () {
	
	}
}
