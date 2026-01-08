using System.Collections;
using System.Collections.Generic;
using UnityEngine;



public class KStar
{
	class PathNode:System.IComparable
	{
		public int fValue;	//前后相加
		public int gValue; //前值
		public int hValue;  //后值
		public PairInt pos, parent;
		public PathNode(PairInt node)	{pos = node;}
		public int CompareTo(object obj)
		{
			PathNode pt = obj as PathNode;
			if (fValue < pt.fValue)			return -1;
			else if (fValue == pt.fValue)	return 0;
			else							return 1;
		}
	}

	int[,] grids = null;//new int[,] { { 0, 0 }, { 0, 0 } };
	int height,width;
	Dictionary<PairInt, PathNode> allNode = new Dictionary<PairInt, PathNode>();

	public KStar(int[,] _grids)
	{
		if (_grids == null)
		{
			Debug.LogError("格子格式错误!!!");
			return;
		}
		foreach (int i in _grids)
		{
			if (i < 0)// || i > 1)
			{
				Debug.LogError("格子格式错误!!!");
				return;
			}
		}
		grids = _grids;
		height = grids.GetLength(0);
		width = grids.GetLength(1);
			
		allNode.Clear();
		for (int i = 0; i < height; i++)
		{
			for (int j = 0; j < width; j++)
			{
				if (grids[i, j] == 0)
				{
					PairInt node = new PairInt(j, i);//非常重要, 要不xy轴会反了
					allNode.Add(node, new PathNode(node));
				}
			}
		}
	}
	List<PathNode> openList = new List<PathNode>();
	List<PathNode> closeList = new List<PathNode>();
	public List<PairInt> findPath(PairInt start, PairInt end)
	{
		List<PairInt> path = new List<PairInt>();
		if (grids == null)
			return path;
		openList.Clear();
		closeList.Clear();
		foreach (var node in allNode.Values)
		{
			node.fValue = 0;
			node.gValue = 0;
			node.hValue = 0;
		}
		if (!allNode.ContainsKey(end))
			return null;
		openList.Add(allNode.TryGet(start, null));
		PathNode curNode = null;
		while (openList.Count > 0)
		{
			openList.Sort();
			curNode = openList[0];
			var nabors = GetNeighbours(curNode.pos);
			foreach (var pn in nabors)
			{
				if (pn.pos == end)
				{
					pn.parent = curNode.pos;
					PairInt tmp = end;
					path.Add(end);
					while (tmp != start)
					{
						//Debug.Log("x:" + tmp.x + ",y:" + tmp.y);
						tmp = allNode[tmp].parent;
						path.Add(tmp);
					}
					path.Reverse();
					return path;
				}
				if (closeList.Contains(pn))
					continue;
				if (!openList.Contains(pn))
					openList.Add(pn);

				pn.hValue = GetDistance(pn.pos, end);
				int gValue = curNode.gValue + GetDistance(pn.pos, curNode.pos);
				if (pn.gValue==0||pn.gValue>gValue)
				{
					pn.gValue = gValue;
					pn.parent = curNode.pos;
				}
				pn.fValue = pn.gValue + pn.hValue;
			}
			openList.Remove(curNode);
			closeList.Add(curNode);
		}
		return path;
	}

	List<PathNode> GetNeighbours(PairInt n)
	{
		List<PathNode> neighbouts = new List<PathNode>();
		//if (allNode.ContainsKey(new Node(n.x - 1, n.y)))
		//	neighbouts.Add(allNode[new Node(n.x - 1, n.y)]);
		//if (allNode.ContainsKey(new Node(n.x + 1, n.y)))
		//	neighbouts.Add(allNode[new Node(n.x + 1, n.y)]);
		//if (allNode.ContainsKey(new Node(n.x, n.y + 1)))
		//	neighbouts.Add(allNode[new Node(n.x, n.y + 1)]);
		//if (allNode.ContainsKey(new Node(n.x, n.y - 1)))
		//	neighbouts.Add(allNode[new Node(n.x, n.y - 1)]);
		for (int i = -1; i < 2; i++)
		{
			for (int j = -1; j < 2; j++)
			{
				PairInt node = new PairInt(n.x + i, n.y + j);
				if (allNode.ContainsKey(node) && node != n)
					neighbouts.Add(allNode[node]);
			}
		}
		return neighbouts;
	}
	int GetDistance(PairInt pos1, PairInt pos2)
	{
		int a = Mathf.Abs(pos1.x - pos2.x);
		int b = Mathf.Abs(pos1.y - pos2.y);
		return Mathf.Min(a, b) * 14 + Mathf.Abs(a - b) * 10;
	}
}