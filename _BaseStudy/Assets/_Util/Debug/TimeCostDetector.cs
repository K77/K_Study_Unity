using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using System.Diagnostics;

public class TimeCostDetector
{
	public static double GetCost(Action action)
	{
		Stopwatch sw = new Stopwatch();
		sw.Start();
		//......
		//此处省略N行执行代码。
		//......
		action();
		sw.Stop();
		UnityEngine.Debug.Log("total time cost: "+sw.Elapsed.TotalMilliseconds);
		return sw.Elapsed.TotalMilliseconds;
	}
}
