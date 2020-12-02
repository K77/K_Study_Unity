using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class QuickSort : BaseSort
{
	public override int[] Sort(int[] arr)
	{
		internalSort(arr, 0, arr.Length - 1);
		return arr;
	}
	private void internalSort(int[] arr, int startInd,int endInd)
	{
		if (endInd <= startInd)
		{
			return;
		}
		else if (endInd == startInd + 1)
		{
			if (arr[startInd]> arr[endInd])
			{
				arr.Swap(startInd, endInd);
			}
		}
		else
		{
			int index = startInd+1;
			for (int i = startInd + 1; i <= endInd; i++)
			{
				if (arr[startInd] > arr[i])
				{
					arr.Swap(index, i);
					index ++;
				}
			}
			arr.Swap(startInd, index-1);
			internalSort(arr,startInd,index-2);
			internalSort(arr, index, endInd);
		}
	}
}