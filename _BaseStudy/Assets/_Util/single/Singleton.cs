using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace ns.singleton
{
	public abstract class Singleton<T> where T : class, new()
	{
		//静态变量
		protected static T _Instance = null;


		public static T Instance
		{
			get
			{
				//如果_Instance空的，new一个再返回
				if (null == _Instance)
					_Instance = new T();
				return _Instance;
			}
		}

		//构造的同时调用初始化函数
		protected Singleton()
		{
			if (null != _Instance)
				throw new System.Exception("This " + (typeof(T)).ToString() + " Singleton is not null !");
			Init();
		}

		public virtual void Init() { }

	}
}
