using UnityEngine;
using UnityEditor;
using System.Collections;
using System.IO;


namespace Mysky.SkyBundle
{
	public class AssetBundlesMenuItems
	{
		/// <summary>
        /// 删除所有的AssetBundle
        /// </summary>
		[MenuItem ("Assets/Build All AssetBundles")]
		static public void BuildAllAssetBundles ()
		{
            ////备份之前打包的资源。
            //string targetPath = Path.Combine(SUtility.AssetBundlesOutputPath, SUtility.GetPlatformName());
            
            //if (Directory.Exists(targetPath))
            //{
            //    FileExec.Move(targetPath, targetPath + System.DateTime.Now.ToString("_yyyy_MMdd_hhmm_ss"));
            //}

            //清理所有的bundle名
            //SBundle.RemoveAll(Application.dataPath + "/ResourcesAssetBundle/ResourcesBase");
            //SBundle.RemoveAll(Application.dataPath + "/ResourcesAssetBundle/ResourcesScene");
            ////按照目录设置bundle名
            SBundle.RenameBundles(Application.dataPath + "/ResourcesAssetBundle/ResourcesBase");

            SBundle.RenameBundles(Application.dataPath + "/ResourcesAssetBundle/ResourcesScene");

            //打包资源
            BuildScript.BuildAssetBundles();

            EditorUtility.DisplayDialog("AssetBundle 打包", "打包所有资源成功", "OK");
		}

        /// <summary>
        /// 打包当前资源
        /// </summary>
        [MenuItem("Assets/Build This AssetBundles")]
        static public void BuildThisAssetBundles()
        {
            UnityEngine.Object[] arr = Selection.GetFiltered(typeof(UnityEngine.Object), SelectionMode.TopLevel);
            if (arr.Length <= 0) return;

            string file = Application.dataPath.Substring(0, Application.dataPath.LastIndexOf('/')) + "/" + AssetDatabase.GetAssetPath(arr[0]);
            
            //清理所有的bundle名
            //SBundle.RemoveAll(Application.dataPath + "/ResourcesAssetBundle/ResourcesBase");
            //SBundle.RemoveAll(Application.dataPath + "/ResourcesAssetBundle/ResourcesScene");
            //按照目录设置bundle名
            SBundle.RenameBundles(file);

            //打包资源
            BuildScript.BuildAssetBundles();

            EditorUtility.DisplayDialog("AssetBundle 打包", file+"打包所有资源成功", "OK");
            AssetDatabase.Refresh();
        }

        /// <summary>
        /// 清除所有缓存
        /// </summary>
        [MenuItem("Assets/Clean Cache")]
        static public void CleanCache()
        {
			//Caching.CleanCache();
			Caching.ClearCache();
		}
	}
}