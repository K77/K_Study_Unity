using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class IntArrEnhance
{
	public static int[,] add(this int[,] arr,int y,int x,int value)
	{
		if (arr.GetLength(0)>y && arr.GetLength(1)>x && y>=0&& x>=0)
		{
			arr[y,x] += value;
		}
		return arr;
	}
}