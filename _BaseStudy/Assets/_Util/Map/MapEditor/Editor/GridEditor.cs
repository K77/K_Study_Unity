//using System.Collections;
//using System.Collections.Generic;
//using UnityEngine;

//using UnityEditor;

//[CustomEditor(typeof(GridManager))]
//public class GridEditor : Editor
//{
	
//    GridManager grid;

//    public void OnEnable()
//    {
//        grid = (GridManager)target;
//        //SceneView.onSceneGUIDelegate = GridUpdate;
//        //grid.Init();
//    }

//	public override void OnInspectorGUI()
//	{
//		GUILayout.BeginHorizontal();
//		GUILayout.Label(" Grid Width ");
//		grid.widthG = EditorGUILayout.FloatField(grid.widthG, GUILayout.Width(50));
//		GUILayout.EndHorizontal();

//		GUILayout.BeginHorizontal();
//		GUILayout.Label(" Grid Height ");
//		grid.heightG = EditorGUILayout.FloatField(grid.heightG, GUILayout.Width(50));
//		GUILayout.EndHorizontal();

//		GUILayout.BeginHorizontal();
//		GUILayout.Label(" row ");
//		grid.row = EditorGUILayout.IntField(grid.row, GUILayout.Width(50));
//		GUILayout.EndHorizontal();

//		GUILayout.BeginHorizontal();
//		GUILayout.Label(" column ");
//		grid.column = EditorGUILayout.IntField(grid.column, GUILayout.Width(50));
//		GUILayout.EndHorizontal();

//        GUILayout.BeginHorizontal();
//        GUILayout.Label(" dragMode ");
//        grid.dragging = EditorGUILayout.Toggle(grid.dragging, GUILayout.Width(50));
//        GUILayout.EndHorizontal();

//        GUI.enabled = grid.dragging;
//        GUILayout.BeginHorizontal();
//        GUILayout.Label(" areaMode ");
//        grid.dragArea = EditorGUILayout.Toggle(grid.dragArea, GUILayout.Width(50));
//        GUILayout.EndHorizontal();

//        GUILayout.BeginHorizontal();
//        GUILayout.Label(" prefab ");
//        grid.prefab = EditorGUILayout.ObjectField(grid.prefab, typeof(GameObject), true) as GameObject;
//        GUILayout.EndHorizontal();

//        SceneView.RepaintAll();
//	}


//	public void OnSceneGUI()
//	{
//		//if (Event.current.type == EventType.MouseDown)
//		//{
//		//	if (Event.current.button == 0)
//		//	{
//		//		Ray worldRay = HandleUtility.GUIPointToWorldRay(Event.current.mousePosition);
//		//		RaycastHit hitInfo;

//		//		if (Physics.Raycast(worldRay, out hitInfo))
//		//		{
//		//			Undo.RegisterUndo(target, "Add Path Node");
//		//			((Path)target).AddNode(hitInfo.point);
//		//		}

//		//		Event.current.Use();
//		//	}
//		//}

//		//for (int i = 0; i < ((Path)target).nodes.Count; i++)
//		//	((Path)target).nodes[i] = Handles.PositionHandle(((Path)target).nodes[i], Quaternion.identity);

//		//Handles.DrawPolyLine(((Path)target).nodes.ToArray());

//		//if (GUI.changed)
//		//	EditorUtility.SetDirty(target);
//	}

//    //int timer = 0;
//    //public Material whiteMat;

//    List<GameObject> changedObj = new List<GameObject>();

//    System.Action<int, int> mouseUpAct;
//    void GridUpdate(SceneView sceneview)
//	{
//		if (/*!(grid.dragging && grid.dragArea) && */Event.current.type == EventType.Layout)
//			HandleUtility.AddDefaultControl(GUIUtility.GetControlID(GetHashCode(), FocusType.Passive));
//		//return;
//		Event e = Event.current;
//        //switch (e.type)
//        //{
//        //	case EventType.MouseDown:
//        //		//Treat your event

//        //		// ...

//        //		// Tell the UI your event is the main one to use, it override the selection in  the scene view
//        //		//GUIUtility.hotControl = controlId;
//        //		// Don't forget to use the event
//        //		Debug.Log(e.button);
//        //		//if (e.button == 1)
//        //		//{

//        //		//}
//        //		e.Use();
//        //		break;
//        //}
//        Ray r = Camera.current.ScreenPointToRay(new Vector3(e.mousePosition.x, -e.mousePosition.y + Camera.current.pixelHeight));
//        Vector3 mousePos = r.origin;
//        if (!grid.dragging)
//		{
//            if (e.type == EventType.MouseDown)
//            {
//                //dragging = true;
//                int row = Mathf.FloorToInt(mousePos.x);
//                int column = Mathf.FloorToInt(mousePos.y);

//                if (AStarController.inited && row >= 0 && column >= 0 && AStarController.allGrids.GetLength(0) > row && AStarController.allGrids.GetLength(1) > column)
//                {
//                    AStarController.allGrids[row, column].ChangeColor();
//                }

//                Debug.Log(row + ", " + column);
//            }
//        }
//        else
//        {
//            if (!grid.dragArea && e.type == EventType.MouseDrag)
//            {
//                int row = Mathf.FloorToInt(mousePos.x);
//                int column = Mathf.FloorToInt(mousePos.y);

//                if (AStarController.inited && row >= 0 && column >= 0 && AStarController.allGrids.GetLength(0) > row && AStarController.allGrids.GetLength(1) > column
//                    && !changedObj.Contains(AStarController.allGrids[Mathf.FloorToInt(mousePos.x), Mathf.FloorToInt(mousePos.y)].gameObject))
//                {
//                    AStarController.allGrids[Mathf.FloorToInt(mousePos.x), Mathf.FloorToInt(mousePos.y)].ChangeColor();
//                    changedObj.Add(AStarController.allGrids[row, column].gameObject);
//                }

//                Debug.Log(row + ", " + column);
//            }
//            if (grid.dragArea && e.type == EventType.MouseDown)
//            {
//                int row = Mathf.FloorToInt(mousePos.x);
//                int column = Mathf.FloorToInt(mousePos.y);

//                mouseUpAct = (x, y) => {
//                    for (int i = 0; i < AStarController.allGrids.GetLength(0); i++)
//                    {
//                        for (int j = 0; j < AStarController.allGrids.GetLength(1); j++)
//                        {
//                            Debug.Log((i - row) * (i - x) + "|" + (j - column) * (j - y));
//                            if ((i - row) * (i - x) <= 0 && (j - column) * (j - y) <= 0)
//                                AStarController.allGrids[i, j].ChangeColor();
//                        }
//                    }
//                };
//            }
//        }
//        if (e.type == EventType.MouseUp)
//        {
//            if (grid.dragging && grid.dragArea && mouseUpAct != null)
//            {
//                int row = Mathf.FloorToInt(mousePos.x);
//                int column = Mathf.FloorToInt(mousePos.y);
//                mouseUpAct(row, column);
//            }
//            changedObj.Clear();
//        }
//        if (e.isKey)
//		{
//			Debug.Log(e.character);
//		}
//		//if (e.isKey && e.character == 'a')
//		//{
//		//	GameObject obj;
//		//	if (Selection.activeObject)
//		//	{
//		//		obj = (GameObject)Instantiate(Selection.activeObject);
//		//		obj.transform.position = new Vector3(mousePos.x, mousePos.y, 0.0f);
//		//	}
//		//}
//	}
//}