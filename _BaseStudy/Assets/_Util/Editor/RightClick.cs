using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
public class RightClick : Editor
{
  [MenuItem("Assets/Copy Asset Path")]
  static void CopyAssetPath()
  {
    string path = ""; 
    if (Selection.assetGUIDs!=null && Selection.assetGUIDs.Length==1)
    {
     path = AssetDatabase.GUIDToAssetPath(Selection.assetGUIDs[0]);
    }
    Debug.LogWarning(path);
    GUIUtility.systemCopyBuffer = path;
  }
  
  
  
  private static TextEditor textEditor = new TextEditor();
  [MenuItem("GameObject/CopyPath _F12", priority = 12)]
  private static void NewMenuOption()
  {
    if (Selection.activeGameObject)
    {
      
      foreach (var VARIABLE in Selection.activeTransform.GetComponentsInChildren<Text>(true))
      {
        Debug.LogWarning("~~~~~~~~~~"+VARIABLE.name);
      }
      string s = GetTransPath(Selection.activeGameObject.transform);
      textEditor.text = s;
      textEditor.OnFocus();
      textEditor.Copy();
      Debug.Log("[CopyPath]:" + s);

    }
  }

  /// <summary>
  /// 获得GameObject在Hierarchy中的完整路径
  /// </summary>
  public static string GetTransPath(Transform trans)
  {
    if (!trans.parent)
    {
      return trans.name;

    }
    return GetTransPath(trans.parent) + "/" + trans.name;
  }
}