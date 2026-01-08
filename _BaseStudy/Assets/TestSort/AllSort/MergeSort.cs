using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MergeSort : BaseSort
{
	public override int[] Sort(int[] arr)
	{
		var list = mergeSort(new List<int>(arr));
		return list.ToArray();
	}
	private List<int> mergeSort(List<int> list)
	{
		if (list.Count > 2)
		{
			var list1 = new List<int>();
			var list2 = new List<int>();
			list1.AddRange(list.GetRange(0, list.Count / 2));
			list2.AddRange(list.GetRange(list.Count / 2, list.Count - list.Count / 2));
			return merge(mergeSort(list1), mergeSort(list2));
		}
		else if (list.Count == 2)
		{
			if (list[0]>list[1])
			{
				list.Swap(0, 1);
			}
			return list;
		}
		else
		{
			return list;
		}
	}
	private List<int> merge(List<int> a, List<int> b)
	{
		var list = new List<int>();
		while(a.Count>0 && b.Count>0){
			if (a[0] < b[0])
			{
				list.Add(a[0]);
				a.RemoveAt(0);
			}
			else
			{
				list.Add(b[0]);
				b.RemoveAt(0);
			}
		}
		list.AddRange(a);
		list.AddRange(b);
		return list;
	}
}