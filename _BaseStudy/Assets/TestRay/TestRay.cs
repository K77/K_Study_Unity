using UnityEngine;
using System.Collections;

public class TestRay : MonoBehaviour {
	int targetMask;
	// Use this for initialization
	void Start () {
//		Ray ray = new Ray ();
		targetMask = LayerMask.GetMask ("Target");
	}
	
	// Update is called once per frame
	void Update () {
//		int mask = 0;
		Ray ray = Camera.main.ScreenPointToRay (Input.mousePosition);//new Ray ();
		RaycastHit hit;
		if (Physics.Raycast (ray, out hit, 200, targetMask)) {
			Debug.Log (hit.transform.gameObject.name);
		}

//		RaycastHit[] hits;
//		hits = Physics.RaycastAll (ray,300,mask);
	}
}
