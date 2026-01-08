//MoveNext 返回false的时候，会跳出去
//MoveNext 每帧都会被调用
using UnityEngine;
using System.Collections;

public abstract class SubIEnumerator : IEnumerator {
	
	public object Current
	{
		get
		{
			return null;
		}
	}
	public bool MoveNext()
	{
		return !IsDone();
	}

	public void Reset()
	{
	}

	abstract public bool Update ();

	abstract public bool IsDone ();
}
