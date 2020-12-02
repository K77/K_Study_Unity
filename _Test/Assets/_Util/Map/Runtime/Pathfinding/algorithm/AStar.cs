using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AStar
{
	public enum POINT_TYPE
	{
		normal,		// 0 可通过
		obstacle,	// 1 障碍
	}

	public class POINT : System.IComparable
	{
		float _gValue, _hValue;
		public float gValue
		{
			get
			{
				return _gValue;
			}
			set
			{
				_gValue = value;
				fValue = AStar.GetFValue(pos, gValue, hValue);
			}
		}

		public float hValue
		{
			get
			{
				return _hValue;
			}
			set
			{
				_hValue = value;
				fValue = AStar.GetFValue(pos, gValue, hValue);
			}
		}
		public float fValue
		{
			get;
			private set;
		}
		public Vector2 pos, parent;
		public POINT_TYPE type;

		public int CompareTo(object obj)
		{
			POINT pt = obj as POINT;
			if (fValue < pt.fValue)
				return -1;
			else if (fValue == pt.fValue)
				return 0;
			else
				return 1;
		}
	}

	public Dictionary<Vector2, POINT> points = new Dictionary<Vector2, POINT>();
	public static Vector2 startPt, endPt;

	public List<POINT> openList = new List<POINT>();
	public List<POINT> closeList = new List<POINT>();

	public bool finish = false;


	public static float GetFValue(Vector2 pt, float gValue, float hValue)
	{
		Vector2 vec1 = pt - startPt;
		Vector2 vec2 = endPt - startPt;
		float fac = Vector3.Cross(new Vector3(vec1.x, vec1.y, 0), new Vector3(vec2.x, vec2.y, 0)).normalized.z > 0 ? 0.01f : -0.01f;
		return gValue + 2f * hValue + fac;
	}

	float GetManhattanDistance(Vector2 pos1, Vector2 pos2)
	{
		return Mathf.Abs(pos1.x - pos2.x) + Mathf.Abs(pos1.y - pos2.y);
	}

	List<POINT> GetNeighbours(Vector2 pt)
	{
		List<POINT> neighbouts = new List<POINT>();
		if (points.ContainsKey(new Vector2(pt.x - 1, pt.y)))
			neighbouts.Add(points[new Vector2(pt.x - 1, pt.y)]);
		if (points.ContainsKey(new Vector2(pt.x + 1, pt.y)))
			neighbouts.Add(points[new Vector2(pt.x + 1, pt.y)]);
		if (points.ContainsKey(new Vector2(pt.x, pt.y + 1)))
			neighbouts.Add(points[new Vector2(pt.x, pt.y + 1)]);
		if (points.ContainsKey(new Vector2(pt.x, pt.y - 1)))
			neighbouts.Add(points[new Vector2(pt.x, pt.y - 1)]);
		return neighbouts;
	}

	public void Init(List<POINT> pts, Vector2 start, Vector2 end)
	{
		foreach (POINT pt in pts)
		{
			points.Add(pt.pos, pt);
		}

		startPt = start;
		endPt = end;

		points[startPt].parent = start;
		points[startPt].gValue = 0;
		points[startPt].hValue = Mathf.Abs(startPt.x - endPt.x) + Mathf.Abs(startPt.y - endPt.y);

		openList.Add(points[startPt]);

		finish = false;
	}

	public void StepNext()
	{
		if (finish)
			return;

		POINT current = openList[0];
		openList.Remove(current);
		closeList.Add(current);
		if (current.pos == endPt)
		{
			finish = true;
			return;
		}

		List<POINT> neighbours = GetNeighbours(current.pos);
		for (int i = 0; i < neighbours.Count; i++)
		{
			if (neighbours[i].type == POINT_TYPE.obstacle || closeList.Contains(neighbours[i]))
				continue;

			bool needSort = false;
			float gValue = GetManhattanDistance(neighbours[i].pos, startPt);
			float hValue = GetManhattanDistance(neighbours[i].pos, endPt);
			float fValue = AStar.GetFValue(neighbours[i].pos, gValue, hValue);

			if (openList.Contains(neighbours[i]))
			{
				if (neighbours[i].fValue > fValue)
				{
					neighbours[i].gValue = gValue;
					neighbours[i].hValue = hValue;
					needSort = true;
				}
			}
			else
			{
				neighbours[i].gValue = gValue;
				neighbours[i].hValue = hValue;
				neighbours[i].parent = current.pos;
				openList.Add(neighbours[i]);
				needSort = true;
			}
			if (needSort)
				openList.Sort();
		}
	}
}