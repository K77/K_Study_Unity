using UnityEngine;
using UnityEditor;
using System.Collections.Generic;
using UnityEngine.SceneManagement;

public class ObjEditorWindows : EditorWindow
{
	public static ObjEditorWindows window;
	static GridManager gridManager;
    Transform mapObjs;

    string row;
	string column;
	public GameObject EditorPrefab;

	//利用构造函数来设置窗口名称
	ObjEditorWindows()
	{
		this.titleContent = new GUIContent("ObjEditor");
	}

	// Add menu named "My Window" to the Window menu
	[MenuItem("MapEditor/ObjEditor Tool")]
	static void Init()
	{
		// Get existing open window or if none, make a new one:
		window = (ObjEditorWindows)EditorWindow.GetWindow(typeof(ObjEditorWindows));
	}
	public static Scene scene
	{
		get
		{
			return SceneManager.GetActiveScene();
		}
	}

	private void OnEnable()
    {
		if (!scene.name.Equals("MapEditor"))
			return;
        SceneView.onSceneGUIDelegate = OnGUIupdate;
        gridManager = GameObject.Find("GridManager").GetComponent<GridManager>();
        if (gridManager != null)
            DestroyImmediate(gridManager);
        gridManager = GameObject.Find("GridManager").AddComponent<GridManager>();
        mapObjs = GameObject.Find("MapObj").transform;
        if (mapObjs.childCount > 0)
        {
            for (int i = 0; i < mapObjs.childCount; i++)
            {
                DestroyImmediate(mapObjs.GetChild(i).gameObject);
            }
        }

        ConfMapObj.Init();
        prefabNames = new string[ConfMapObj.dicConf.Count];
        int j = 0;
        foreach (var item in ConfMapObj.dicConf.Values)
        {
            prefabNames[j] = item.url + string.Format(": {0}×{1} ", item.height, item.width);
            j++;
        }

        lastPrefabIndex = -1;
    }
    private void OnDisable()
    {
		if (!scene.name.Equals("MapEditor"))
			return;
		Save();
        if (curObj != null)
        {
            DestroyImmediate(curObj);
            curObj = null;
        }
    }

    int optionModeIndex = 0;
    string[] options = { "Click", "DragLine", "DragArea" };
    int prefabIndex = 0;
    int lastPrefabIndex = -1;
    GameObject curObj;
    string[] prefabNames;
    Vector2 scrollPos = new Vector2(0, 0);
    ConfMapObj curMap;
    bool adding = false;
    GameObject toAddObj;
    string row1;
    string column1;
    void OnGUI()
    {
		if (!scene.name.Equals("MapEditor"))
			return;
		GUI.skin.button.fontSize = 12;
        GUI.skin.label.fontSize = 12;
        GUI.skin.textField.fontSize = 12;

        GUIStyle textStyle = new GUIStyle("textfield");
        GUIStyle buttonStyle = new GUIStyle("button");
        textStyle.active = buttonStyle.active;
        textStyle.onNormal = buttonStyle.onNormal;
        textStyle.fontSize = 12;

        GUILayout.Label("MapObjs:");
        scrollPos = GUILayout.BeginScrollView(scrollPos, false, true/*, GUILayout.Width(450)*/, GUILayout.Height(120));
        {
            prefabIndex = GUILayout.SelectionGrid(prefabIndex, prefabNames, 1, textStyle);
        }
        GUILayout.EndScrollView();

        GUILayout.Space(10);
        if (lastPrefabIndex != prefabIndex)
        {
            if (lastPrefabIndex != -1)
                Save();

            int timer = 0;
            foreach (var item in ConfMapObj.dicConf.Values)
            {
                if (timer == prefabIndex)
                {
                    curMap = item;
                    GameObject temp = Instantiate(Resources.Load<GameObject>("MapObj/" + item.url), mapObjs);
                    temp.transform.position = Vector3.zero;
                    gridManager.Init(curMap, prefabIndex);
                    if (curObj != null)
                        DestroyImmediate(curObj);
                    curObj = temp;
                    break;
                }
                timer++;
            }
            lastPrefabIndex = prefabIndex;

            row = curMap.height.ToString();
            column = curMap.width.ToString();
        }
        GUILayout.Space(10);
        row = EditorGUILayout.TextField("Row", row);
        GUILayout.Space(10);
        column = EditorGUILayout.TextField("Column", column);

        GUILayout.Space(10);
        GUIContent label = new GUIContent("OptionModel");
        optionModeIndex = EditorGUILayout.Popup(label, optionModeIndex, options);

        GUILayout.Space(10);
        if (GUILayout.Button("ResetAll"))
        {
            gridManager.ResetAllGrid();
        }

        GUILayout.Space(10);
        GUILayout.BeginHorizontal();
        if (GUILayout.Button("ToAddOne"))
        {
            adding = !adding;
            toAddObj = null;
            formatWrong = false;
        }
        if (GUILayout.Button("Delete"))
        {
            gridManager.Delete();
            InitView();
        }
        if (gridManager.list_Delete.Count > 0)
        {
            if (GUILayout.Button("Undo Delete"))
            {
                gridManager.UndoDelete();
                InitView();
            }
        }
        GUILayout.EndHorizontal();

        if (adding)
        {
            GUIAddArea();
        }

        GUILayout.Space(10);
        if (GUILayout.Button("Save"))
        {
            Save();
            int timer = 0;
            foreach (var item in ConfMapObj.dicConf.Values)
            {
                if (timer == prefabIndex)
                {
                    curMap = item;
                    gridManager.Init(curMap, prefabIndex);
                    break;
                }
                timer++;
            }
        }
    }

    bool formatWrong = false;
    private void GUIAddArea()
    {
        GUILayout.Space(10);
        toAddObj = EditorGUILayout.ObjectField("MapObj", toAddObj, typeof(GameObject), true) as GameObject;
        if (toAddObj != null)
        {
            for (int i = 0; i < ConfMapObj._Conf.MapObj.Count; i++)
            {
                if (toAddObj.name == ConfMapObj._Conf.MapObj[i].url)
                {
                    ErrorReminder("This obj is already exist ！！");
                    return;
                }
            }
            GUILayout.Space(10);
            row1 = EditorGUILayout.TextField("Row", row1);
            GUILayout.Space(10);
            column1 = EditorGUILayout.TextField("Column", column1);
            GUILayout.Space(10);
            if (GUILayout.Button("Add"))
            {
                int rowCount, columnCount;
                if (int.TryParse(row1, out rowCount) && int.TryParse(column1, out columnCount))
                {
                    gridManager.Add(rowCount, columnCount, toAddObj);
                    toAddObj = null;
                    adding = false;
                    row1 = string.Empty;
                    column1 = string.Empty;
                    formatWrong = false;
                    InitView();
                }
                else
                    formatWrong = true;
            }
            if (formatWrong)
                ErrorReminder("row or column's format was wrong ！！");
        }
    }
    private void ErrorReminder(string error)
    {
        GUILayout.Space(10);
        Color ori = GUI.color;
        int size = GUI.skin.label.fontSize;
        GUI.skin.label.fontSize = 16;
        GUI.color = Color.red;
        GUILayout.Label(error);
        GUI.color = ori;
        GUI.skin.label.fontSize = size;
    }

    private void InitView()
    {
        prefabNames = new string[ConfMapObj.dicConf.Count];
        int j = 0;
        foreach (var item in ConfMapObj.dicConf.Values)
        {
            prefabNames[j] = item.url + string.Format(": {0}×{1} ", item.height, item.width);
            j++;
        }
    }
    private void Save()
    {
        gridManager.Save(int.Parse(row), int.Parse(column));
        InitView();
    }

    List<GameObject> changedObj = new List<GameObject>();
    System.Action<int, int> mouseDragAct;
    void OnGUIupdate(SceneView view)
    {
        if (!scene.name.Equals("MapEditor"))
            return;
        if (Event.current.type == EventType.Layout)
            HandleUtility.AddDefaultControl(GUIUtility.GetControlID(GetHashCode(), FocusType.Passive));
        Event e = Event.current;

        if (e.button != 0)
            return;

        Ray r = Camera.current.ScreenPointToRay(new Vector3(e.mousePosition.x, -e.mousePosition.y + Camera.current.pixelHeight));
        Vector3 mousePos = r.origin;
        if (optionModeIndex == 0)
        {
            if (e.type == EventType.MouseDown)
            {
                //dragging = true;
                int column = Mathf.FloorToInt(mousePos.x);
                int row = Mathf.FloorToInt(mousePos.y);

                if (gridManager.allGrids != null && row >= 0 && column >= 0 && gridManager.allGrids.GetLength(0) > row && gridManager.allGrids.GetLength(1) > column)
                {
                    gridManager.allGrids[row, column].ChangeColor();
                }

                Debug.Log(row + ", " + column);
            }
        }
        else
        {
            if (optionModeIndex == 1 && e.type == EventType.MouseDrag)
            {
                int column = Mathf.FloorToInt(mousePos.x);
                int row = Mathf.FloorToInt(mousePos.y);

                if (gridManager.allGrids != null && row >= 0 && column >= 0 && gridManager.allGrids.GetLength(0) > row && gridManager.allGrids.GetLength(1) > column
                    && !changedObj.Contains(gridManager.allGrids[row, column].gameObject))
                {
                    gridManager.allGrids[row, column].ChangeColor();
                    changedObj.Add(gridManager.allGrids[row, column].gameObject);
                }

                Debug.Log(row + ", " + column);
            }
            if (optionModeIndex == 2 && e.type == EventType.MouseDown)
            {
                int column = Mathf.FloorToInt(mousePos.x);
                int row = Mathf.FloorToInt(mousePos.y);

                mouseDragAct = (x, y) => {
                    for (int i = 0; i < gridManager.allGrids.GetLength(0); i++)
                    {
                        for (int j = 0; j < gridManager.allGrids.GetLength(1); j++)
                        {
                            if ((i - row) * (i - x) <= 0 && (j - column) * (j - y) <= 0)
                            {
                                if (!changedObj.Contains(gridManager.allGrids[i, j].gameObject))
                                {
                                    gridManager.allGrids[i, j].ChangeColor();
                                    changedObj.Add(gridManager.allGrids[i, j].gameObject);
                                }
                            }
                            else
                            {
                                if (changedObj.Contains(gridManager.allGrids[i, j].gameObject))
                                {
                                    gridManager.allGrids[i, j].ChangeColor();
                                    changedObj.Remove(gridManager.allGrids[i, j].gameObject);
                                }
                            }
                        }
                    }
                };
            }
            if (optionModeIndex == 2 && e.type == EventType.MouseDrag)
            {
                if (mouseDragAct != null)
                {
                    int column = Mathf.FloorToInt(mousePos.x);
                    int row = Mathf.FloorToInt(mousePos.y);
                    mouseDragAct(row, column);
                }
            }
        }
        if (e.type == EventType.MouseUp)
        {
            changedObj.Clear();
        }
    }
}