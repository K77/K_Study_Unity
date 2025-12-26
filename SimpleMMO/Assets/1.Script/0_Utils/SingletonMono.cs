// using System.Collections;
// using System.Collections.Generic;
// using UnityEngine;
// using ns.singleton;
// namespace ns.singleton
// {
// 	class SingleRoot
// 	{
// 		public static GameObject root;
// 	}
// }
//
//
// public abstract class SingletonMono<T> : MonoBehaviour where T : SingletonMono<T>
// {
// 	public bool inited = false;
// 	public virtual void init()
// 	{
// 		Debug.LogError("init of SingletonMono does not override");
// 	}
//
// 	public virtual void reset()
// 	{
// 		Debug.LogError("reset of SingletonMono does not override");
// 	}
//
//
// 	protected static T _Instance = null;
// 	public static T Instance
// 	{
// 		get
// 		{
// 			if (null == _Instance)
// 			{
// 				if (SingleRoot.root == null)
// 				{
// 					SingleRoot.root = new GameObject("SingleRoot");
// 					DontDestroyOnLoad(SingleRoot.root);
// 				}
//
// 				//寻找是否存在当前单例类对象
// 				GameObject go = GameObject.Find(typeof(T).Name);
// 				//GameObject go = (GameObject.FindObjectOfType(typeof(T)) as GameObject);
// 				if (go == null)
// 				{
// 					//new一个并添加一个单例脚本
// 					go = new GameObject(typeof(T).Name);
// 					_Instance = go.AddComponent<T>();
// 				}
// 				else
// 				{
// 					if (go.GetComponent<T>() == null)
// 					{
// 						go.AddComponent<T>();
// 					}
// 					_Instance = go.GetComponent<T>();
// 				}
// 				go.transform.parent = SingleRoot.root.transform;
// 				//在切换场景的时候不要释放这个对象
// 				DontDestroyOnLoad(go);
// 			}
// 			return _Instance;
// 		}
// 	}
// }