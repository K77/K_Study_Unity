using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class DicEnhance
{
	public static Dictionary<TKey, TValue> TryAdd<TKey, TValue>(this Dictionary<TKey, TValue> dict, TKey key, TValue value)
	{
		if (dict.ContainsKey(key) == false) dict.Add(key, value);
		return dict;
	}
	/// <summary>
	/// 将键和值添加或替换到字典中：如果不存在，则添加；存在，则替换
	/// </summary>
	public static Dictionary<TKey, TValue> AddOrReplace<TKey, TValue>(this Dictionary<TKey, TValue> dict, TKey key, TValue value)
	{
		dict[key] = value;
		return dict;
	}
	public static TValue TryGet<TKey, TValue>(this Dictionary<TKey, TValue> dict, TKey key, TValue defaultValue)// = default(TValue))
	{
		if (key == null || dict.ContainsKey(key) == false)
			return defaultValue;
		return dict[key];
	}

	public static IList<T> Swap<T>(this IList<T> list, int indexA, int indexB)
	{
		T tmp = list[indexA];
		list[indexA] = list[indexB];
		list[indexB] = tmp;
		//string strTmp = "";
		//foreach (var tmp1 in list) {
		//	strTmp += (tmp1 + ",");
		//}
		//Debug.Log(strTmp);
		return list;
	}
	public static IList<T> TryRemove<T>(this IList<T> list, T t)
	{
		if (list.Contains(t))
			list.Remove(t);
		return list;
	}
}