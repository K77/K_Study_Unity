using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.Serialization;

public static class GOEnhance  {
	static public GameObject CreateDontDestroy(string name = null)
	{
		GameObject obj;
		if (string.IsNullOrEmpty(name))
			obj = new GameObject();
		else
			obj = new GameObject(name);
		GameObject.DontDestroyOnLoad(obj);
		return obj;
	}
	static public GameObject CreateDontDestroy<T>(string name = null) where T : Component
	{
		GameObject obj = CreateDontDestroy(name);
		obj.AddComponent<T>();
		return obj;
	}
	static public T CreateMono<T>(string name = null) where T : MonoBehaviour
	{
		GameObject obj = CreateDontDestroy(name);
		return obj.AddComponent<T>();
	}
	public static bool SetParent(this GameObject obj, GameObject p)
	{
		if (obj == null || p == null)
			return false;
		obj.transform.SetParent(p.transform);
		obj.transform.localPosition = Vector3.zero;
		obj.transform.localRotation = Quaternion.identity;
		obj.transform.localScale = Vector3.one;
		obj.transform.SetAsLastSibling();
		return true;
	}
	public static bool SetParent(this MonoBehaviour obj, GameObject p,bool reset = true)
	{
		if (obj == null || p == null)
			return false;
		obj.transform.SetParent(p.transform);
		if (reset)
		{
			obj.transform.localPosition = Vector3.zero;
			obj.transform.localRotation = Quaternion.identity;
			obj.transform.localScale = Vector3.one;
		}

		return true;
	}
	public static void ResetPos(this GameObject obj)
	{
		obj.transform.localPosition = Vector3.zero;
		obj.transform.localRotation = Quaternion.identity;
	}

	public static bool SetActive(this MonoBehaviour obj, bool active)
	{
		if (obj == null)
			return false;
		obj.gameObject.SetActive(active);
		return true;
	}
}
