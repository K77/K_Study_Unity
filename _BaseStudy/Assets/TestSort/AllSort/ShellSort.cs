using System.Collections.Generic;
using UnityEngine;

public class ShellSort : BaseSort
{
	public override int[] Sort(int[] arr)
	{
		List<int> list = new List<int>();
		int temp = Mathf.FloorToInt(Mathf.Sqrt(arr.Length));
		while (temp > 1)
		{
			list.Add(temp);
			temp = Mathf.FloorToInt(Mathf.Sqrt(temp));
		}
		list.Add(1);

		for (int i = 0; i < list.Count; i++)
		{
			internalSort(arr, list[i]);
		}
		return arr;
	}
	private void internalSort(int[] arr, int step)
	{
		//int tmp = arr[0];
		for (int i=step;i<arr.Length;i+=step)
		{
			int tmpStep = i - step;
			int tmpValue = arr[i];
			while (tmpStep >= 0)
			{
				if (tmpValue > arr[tmpStep])
				{
					break;
				}
				arr[tmpStep + step] = arr[tmpStep];
				tmpStep -= step;
			}
			arr[tmpStep+step] = tmpValue;
		}
	}
}