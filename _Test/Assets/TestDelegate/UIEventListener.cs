using UnityEngine;
using System.Collections;

public class UIEventListener : MonoBehaviour {
	public delegate void VoidDelegate(GameObject go);//,string id = null);
	public VoidDelegate onClick;
	protected void OnClick(){
		if (onClick != null)
			onClick (gameObject);
	}
	public static UIEventListener Get(GameObject go){
		UIEventListener listener = go.GetComponent<UIEventListener>();
		if (listener == null)
			listener = go.AddComponent<UIEventListener> ();
		return listener;
	}
}
