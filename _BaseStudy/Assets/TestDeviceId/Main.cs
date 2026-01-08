using UnityEngine;
using System.Collections;

public class Main : MonoBehaviour {

	// Use this for initialization
	void Start () {
		Debug.Log (SystemInfo.deviceUniqueIdentifier);
		Debug.Log (SystemInfo.graphicsDeviceID);
		//5a5bb3c96b5af4ee33c6c6d4d73a35eb9b8c2e05
	}
	
	// Update is called once per frame
	void Update () {
	
	}

	void OnGUI ()
	{
		GUI.Button (new Rect (1,1,333,33), SystemInfo.deviceUniqueIdentifier);
//		GUI.Label(new Rect(Screen.width / 2, Screen.height, 100, 100), "test");
//		GUI.Box (Rect (10,10,100,90), "Loader Menu");
//
//		// Make the first button. If it is pressed, Application.Loadlevel (1) will be executed
//		if (GUI.Button (Rect (20,40,80,20), "Level 1")) {
//			Application.LoadLevel (1);
//		}
//
//		// Make the second button.
//		if (GUI.Button (Rect (20,70,80,20), "Level 2")) {
//			Application.LoadLevel (2);
//		}
	}
}
