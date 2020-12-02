using UnityEngine;
using System.Collections;

public class TestAudio : MonoBehaviour {

	// Use this for initialization
	void Start () {
		GameObject obj = new GameObject ();
		obj.AddComponent<AudioSource> ();
		AudioSource audio = new AudioSource ();
		audio.ignoreListenerPause = true;
		audio.priority = 0;
	}
	
	// Update is called once per frame
	void Update () {
	
	}
}
