using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

/// <summary>
/// 格子类型
/// </summary>
public enum GridType
{
	Normal,
	Start,
	End,
	Obstacle
}

public class GridItem : MonoBehaviour,IComparable {

	//格子坐标
	public int x,y;
	//FGH
	public int F,G,H;
	//父格子
	public GridItem parent;
	//格子类型
	private GridType gridType;
	public GridType MyGridType
	{
		get
		{ 
			return gridType;
		}
		set
		{ 
			gridType = value;
			////设置演示颜色
			//Color tempColor = Color.white;
			//switch (gridType) {
			//case GridType.Start:
			//	tempColor = Color.red;
			//	break;
			//case GridType.End:
			//	tempColor = Color.green;
			//	break;
			//case GridType.Obstacle:
			//	tempColor = Color.blue;
			//	break;
			//default:
			//	break;
			//}
			////上色
			//SetColor(tempColor);
		}
	}

    public Material redMat;
    public Material greenMat;
    static Material[] color;

    int timer = 0;
    public int grid { get { return timer % 2; } }
    public void ChangeColor()
    {
        if (color == null)
        {
            redMat = Resources.Load<Material>("Matarial/red");
            greenMat = Resources.Load<Material>("Matarial/green");
            color = new Material[2] { redMat, greenMat };
        }

        GetComponent<MeshRenderer>().material = color[timer++ % 2];
    }

	//private MeshRenderer meshRenderer;

	//void Awake()
	//{
	//	meshRenderer = GetComponent<MeshRenderer> ();
	//}

	//public void SetColor(Color c)
	//{
	//	meshRenderer.material.color = c;
	//}

	public int CompareTo (object obj)
	{
		GridItem target = obj as GridItem;
		if (F < target.F) {
			return -1;
		} else if (F > target.F) {
			return 1;
		} else {
			return 0;
		}
	}
}