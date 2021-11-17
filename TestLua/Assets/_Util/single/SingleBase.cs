using UnityEngine;
using System.Collections.Generic;
using System;
//本类为非mono类，严禁直接使用update没帧执行逻辑
//如果要每帧执行逻辑，需要写在DoUpdate中，并且在需要的时候显式调用DoUpdate
public abstract class SingleBase : MonoBehaviour
{
	public bool inited { get; protected set; }
	public bool initing { get;protected set; }
	protected static List<SingleBase> listSingle = new List<SingleBase>();
	protected static GameObject singleRoot = GOEnhance.CreateDontDestroy("RootSingle");

	protected Action initComplete;//一般只有特殊的初始化才会调用:单独初始化并且要是异步初始化
	public virtual void Init(Action initComplete = null)
	{
		inited = false;
		initing = true;
		this.initComplete = initComplete;
	}
	public virtual void InitDone()
	{
		inited = true;
		initing = false;
		initComplete?.Invoke();
	}
	protected virtual void DoUpdate() { }
	protected virtual void DoUpdate100(float deltaTime = 0.1f) { }

	public virtual void OnReConnect() { }
	public virtual SingleBase Dispose() { initing = false; inited = false; return this; }

	public static void DisposeAll()//考虑时序,先后关系. 是不是永远不应该调用???
	{
		for (int i = 0; i < listSingle.Count; i++)
		{
			if (listSingle[i] == null)
			{
				continue;
			}

			listSingle[i].Dispose();
		}
	}
	public static void UpdateAll() { }

	static float deltaTime = 0f;
	public static void BaseUpdate()
	{
		deltaTime += Time.deltaTime;
		for (int i = 0; i < listSingle.Count; i++)
		{
			if (listSingle[i] == null)
			{
				continue;
			}

			listSingle[i].DoUpdate();
			if (deltaTime > 0.1f)
			{
				listSingle[i].DoUpdate100(0.1f);
			}
		}
		if (deltaTime > 0.1f)
		{
			deltaTime -= 0.1f;
		}
	}
}

public abstract class SingleMono<T> : SingleBase where T : SingleBase
{
	static T _Instance = null;

	public static T instance
	{
		get
		{
			return GetInstance();
		}
	}

	public static T GetInstance()
	{
		if (_Instance == null)
		{
			GameObject gObj = GOEnhance.CreateDontDestroy(typeof(T).Name);
			gObj.SetParent(singleRoot);

			_Instance = gObj.AddComponent<T>();
			listSingle.Add(_Instance);
		}
		return _Instance;
	}
}
