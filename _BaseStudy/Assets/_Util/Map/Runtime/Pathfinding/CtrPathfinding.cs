using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CtrPathfinding : SingleMono<CtrPathfinding>
{
	//0代表没有障碍, 1代表有障碍
	int[,] _nodes = new int[,] { {0,0 },{0,0 } };
	public void InitData(int[,] nodes)
	{
		_nodes = nodes;
		Dispose();
	}
	//public List<node> find(node start,node end)
	//{
	//	return null;
	//}
	public override SingleBase Dispose()
	{
		_nodes = null;
		return base.Dispose();
	}
}
