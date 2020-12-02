using System.Collections;
using System.Collections.Generic;
using System.Text;
using UnityEditor;
using UnityEngine;

public class GridManager : MonoBehaviour
{
    public float widthG = 1.0f;
    public float heightG = 1.0f;
    public int row = 128;
    public int column = 128;
    public bool dragging = true;
    public bool dragArea = true;
    public GameObject prefab;

    //[MenuItem("CONTEXT/GridManager/Init")]
    //public static void _Init(MenuCommand cmd)
    //{
    //    GridManager instance = cmd.context as GridManager;
    //    AStarController.Dispose();
    //    AStarController.Init(instance.row, instance.column);
    //    if (instance.prefab != null)
    //    {
    //        GameObject obj = Instantiate(instance.prefab, GameObject.Find("Items").transform);
    //        obj.transform.position = new Vector3(instance.column / 2f, instance.row / 2f, obj.transform.localScale.y);
    //    }
    //}

    //[MenuItem("CONTEXT/GridManager/Save")]
    //public static void _Save(MenuCommand cmd)
    //{
    //    AStarController.Dispose();
    //}

    int index = -1;
    public void Init(ConfMapObj map, int index)
    {
        Dispose();
        list_Delete.Clear();
        this.index = index;
        InitAllGrids(map);
    }
    public void Add(int row, int column, GameObject obj)
    {
        ConfMapObj._ConfObj temp = new ConfMapObj._ConfObj();
        temp.url = obj.name;
        temp.h = row;
        temp.w = column;
        StringBuilder grid = new StringBuilder();
        for (int i = 0; i < row; i++)
        {
            for (int j = 0; j < column; j++)
            {
                grid.Append(0);
            }
            grid.Append("|");
        }
        temp.grid = grid.ToString(0, grid.Length - 1);
        ConfMapObj._Conf.MapObj.Add(temp);
        UtilFile.writeFile(Application.dataPath + "/StreamingAssets/Map/_MapObj.json",JsonUtility.ToJson(ConfMapObj._Conf,true));
        ConfMapObj.Init();
    }

    public List<ConfMapObj._ConfObj> list_Delete = new List<ConfMapObj._ConfObj>();
    public void Delete()
    {
        list_Delete.Add(ConfMapObj._Conf.MapObj[index]);
        ConfMapObj._Conf.MapObj.RemoveAt(index);
		UtilFile.writeFile(Application.dataPath + "/StreamingAssets/Map/_MapObj.json", JsonUtility.ToJson(ConfMapObj._Conf, true));
		ConfMapObj.Init();
        index = -1;
        Dispose();
    }
    public void UndoDelete()
    {
        ConfMapObj._Conf.MapObj.Add(list_Delete[list_Delete.Count - 1]);
        list_Delete.RemoveAt(list_Delete.Count - 1);
		UtilFile.writeFile(Application.dataPath + "/StreamingAssets/Map/_MapObj.json", JsonUtility.ToJson(ConfMapObj._Conf, true));
		ConfMapObj.Init();
    }

    public void ResetAllGrid()
    {
        foreach (var item in allGrids)
        {
            if (item.grid == 1)
                item.ChangeColor();
        }
    }
    public void Save(int row, int column)
    {
        if (index == -1)
            return;

        StringBuilder grid = new StringBuilder();
        for (int i = 0; i < allGrids.GetLength(0); i++)
        {
            for (int j = 0; j < allGrids.GetLength(1); j++)
            {
                grid.Append(allGrids[i, j].grid);
            }
            grid.Append("|");
        }
        ConfMapObj._Conf.MapObj[index].grid = grid.ToString(0, grid.Length - 1);
        ConfMapObj._Conf.MapObj[index].h = row;
        ConfMapObj._Conf.MapObj[index].w = column;

		UtilFile.writeFile(Application.dataPath + "/StreamingAssets/Map/_MapObj.json", JsonUtility.ToJson(ConfMapObj._Conf, true));

		Dispose();
        index = -1;
        ConfMapObj.Init();
    }

    private void OnDrawGizmos()
    {
        Vector3 pos = Vector3.zero;//Camera.current.transform.position;
                                   
        Gizmos.color = Color.black;
        for (float y = pos.y; y < pos.y + row + 1; y++)
        {
            Gizmos.DrawLine(new Vector3(0, y, 0.0f), new Vector3(column, y, 0.0f));
        }

        for (float x = pos.x; x < pos.x + column + 1; x++)
        {
            Gizmos.DrawLine(new Vector3(x, 0f, 0.0f), new Vector3(x, row, 0.0f));
        }
    }

    private GameObject gridPrefab;
    public GridItem[,] allGrids = new GridItem[0, 0];
    private void InitAllGrids(ConfMapObj map)
    {
        allGrids = new GridItem[map.height, map.width];

        Transform list = GameObject.Find("Items").transform;
        gridPrefab = Resources.Load<GameObject>("Grid");
        //遍历生成格子
        for (int i = 0; i < allGrids.GetLength(0); i++)
        {
            for (int j = 0; j < allGrids.GetLength(1); j++)
            {
                //生成
                GridItem currentGrid = Instantiate(gridPrefab, list).GetComponent<GridItem>();
                //设置方块的世界坐标
                currentGrid.transform.position = new Vector3(j + 0.5f, i + 0.5f, 0);
                //设置格子坐标
                currentGrid.y = i;
                currentGrid.x = j;
                //存储起来
                allGrids[i, j] = currentGrid;
                if (map.grid[i, j] > 0)
                {
                    currentGrid.ChangeColor();
                }
            }
        }
    }

    public void Dispose()
    {
        Transform list = GameObject.Find("Items").transform;
        List<GameObject> temp = new List<GameObject>();
        for (int i = 0; i < list.childCount; i++)
        {
            temp.Add(list.GetChild(i).gameObject);
        }
        for (int i = 0; i < temp.Count; i++)
        {
            DestroyImmediate(temp[i]);
        }

        allGrids = new GridItem[0, 0];
    }
}