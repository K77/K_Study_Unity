using UnityEngine;
using UnityEditor;
using System.Collections;
using System.Collections.Generic;
using System.IO;


//http://blog.csdn.net/janeky/article/details/17652021
//http://zhang247124629.iteye.com/blog/2114164

namespace Mysky.SkyBundle
{

    public class SBundle : MonoBehaviour
    {
        /// <summary>
        /// 打包bundle的扩展名
        /// </summary>
        private const string M_BUNDLENAME = ".b";

        /// <summary>
        /// 排除的扩展名
        /// </summary>
        private const string M_HIDNAME1 = ".meta";

        /// <summary>
        /// 删除所有文件中固有的 AssetBundle 信息
        /// </summary>
        public static void RemoveAll(string updateFile)
        {
            RemoveAll(updateFile, null);
        }
        private static void RemoveAll(string updateFile, AssetData objs)
        {
            FileInfo rootFileInfo = new FileInfo(updateFile);

            //如果该目录的后缀是 ".bundle"，则打包到同一个bundle中
            if (objs != null)
            {
                foreach (string path in Directory.GetFileSystemEntries(updateFile))
                {
                    FileInfo fileInfo = new FileInfo(path);
                    if (File.Exists(path))
                    {
                        //去掉“.meta”文件
                        if (!TestExtensionName(path, M_HIDNAME1))
                        {
                            string dir = path.Substring(Application.dataPath.Length - 6, path.Length - Application.dataPath.Length + 6);
                            AssetImporter asset = AssetImporter.GetAtPath(dir);
                            asset.assetBundleName = "";
                            //asset.assetBundleVariant = "";
                            objs.list.Add(asset);
                        }
                    }
                    //文件夹
                    else
                    {
                        RemoveAll( path, objs);
                    }
                }
            }
            // 要生成的目录，如果不存则创建
            else if (TestExtensionName(rootFileInfo.Name, M_BUNDLENAME))
            {
                objs = new AssetData();
                objs.name = "";

                RemoveAll(updateFile, objs);
            }
            else
            {
                foreach (string path in Directory.GetFileSystemEntries(updateFile))
                {
                    if (!File.Exists(path))
                    {
                        FileInfo fileInfo = new FileInfo(path);
                        RemoveAll( path , null );
                    }
                }
            }

        }

        /// <summary>
        /// 自动命名AssetBundle文件
        /// </summary>
        /// <param name="assetBundleName"></param>
        /// <param name="updateFile"></param>
        public static void RenameBundles( string updateFile)
        {
            RenameBundles_self(updateFile);
        }
        private static void RenameBundles_self( string updateFile, AssetData objs = null)
        {

            FileInfo rootFileInfo = new FileInfo(updateFile);

            //如果该目录的后缀是".bundle"，则打包到同一个bundle中
            if (objs != null)
            {
                foreach (string path in Directory.GetFileSystemEntries(updateFile))
                {
                    FileInfo fileInfo = new FileInfo(path);
                    if (File.Exists(path))
                    {
                        //去掉“.meta”文件
                        if (!TestExtensionName(path, M_HIDNAME1))
                        {
                            string dir = path.Substring(Application.dataPath.Length - 6, path.Length - Application.dataPath.Length + 6);
                            AssetImporter asset = AssetImporter.GetAtPath(dir);
                            asset.assetBundleName = objs.name;
                            asset.assetBundleVariant = null;
                            objs.list.Add(asset);
                        }
                    }
                    //文件夹
                    else
                    {
                        RenameBundles_self( path, objs);
                    }
                }
            }
            // 要生成的目录，如果不存则创建
            else if (TestExtensionName(rootFileInfo.Name, M_BUNDLENAME))
            {
                objs = new AssetData();
                //Debug.LogError("updateFile:"+updateFile);
                //Debug.LogError("Application.dataPath:" + (Application.dataPath + "/ResourcesAssetBundle/"));
                string subString = Application.dataPath + "/ResourcesAssetBundle/";
                string newString = updateFile.Substring(subString.Length,updateFile.Length- subString.Length);
                //Debug.LogError("newString:" + (newString));

                objs.name = InterceptionName(newString, M_BUNDLENAME);
                objs.name = objs.name.ToLower();

                RenameBundles_self(updateFile, objs);
            }
            else
            {
                foreach (string path in Directory.GetFileSystemEntries(updateFile))
                {
                    if (!File.Exists(path))
                    {
                        FileInfo fileInfo = new FileInfo(path);
                        RenameBundles_self(path);
                    }
                }
            }

        }
        

        /// <summary>
        /// 去掉制定后缀
        /// </summary>
        /// <param name="file">要去掉后缀的文件路径</param>
        /// <param name="extensionName">后缀名</param>
        /// <returns></returns>
        private static string InterceptionName(string file, string extensionName)
        {
            int len = extensionName.Length;
            if (TestExtensionName(file, extensionName))
                return file.Substring(0, file.Length - len);
            else
            {
                Debug.LogError("路径："+ file + "中不包含");
            }
            return file;
        }

        /// <summary>
        /// 检测是否是特定后缀
        /// </summary>
        /// <param name="file"></param>
        /// <param name="extensionName"></param>
        /// <returns></returns>
        private static bool TestExtensionName(string file, string extensionName)
        {
            int len = extensionName.Length;

            if (file.Length >= len && file.Remove(0, file.Length - len).Equals(extensionName))
            {
                return true;
            }
            return false;
        }

        private class AssetData
        {
            public List<AssetImporter> list = new List<AssetImporter>();
            public string name;
        }
    }











    ///// <summary>
    ///// 
    ///// </summary>
    ///// <param name="name"></param>
    ///// <param name="updateFile"></param>
    ///// <param name="saveFile"></param>
    //private static void SetAssetBundleName(string name,string updateFile,string saveFile)
    //{
    //    if (!Directory.Exists(saveFile))//如果不存在就创建file文件夹
    //    {
    //        Directory.CreateDirectory(saveFile);
    //        Debug.Log("创建了目录：" + saveFile); 
    //    }

    //    List<Object> objs = new List<Object>();

    //    foreach (string path in Directory.GetFileSystemEntries(updateFile))
    //    {
    //        FileInfo fileInfo = new FileInfo(path);
    //        //去掉“.meta”文件
    //        if (".meta".Equals(path.Remove(0, path.Length - 5))) { }
    //        //文件
    //        else if (File.Exists(path))
    //        {
    //            string dir = path.Substring(Application.dataPath.Length - 6, path.Length - Application.dataPath.Length + 6);
    //            //AssetImporter asset = AssetImporter.GetAtPath(dir); 
    //            Object asset = AssetDatabase.LoadMainAssetAtPath(dir);
    //            objs.Add(asset);
    //        }
    //        //文件夹
    //        else
    //        {
    //            //SetAssetBundleName(name + "/" + fileInfo.Name, path, saveFile + "/" + fileInfo.Name); 
    //        }
    //    }

    //    Object[] objsarray = new Object[objs.Count];
    //    for (int i = 0; i < objs.Count; i++)
    //    {
    //        objsarray[i] = objs[i];
    //    }
    //    FileInfo fileInfo2 = new FileInfo(saveFile);
    //    Debug.LogError("saveFile:" + saveFile +"/"+ fileInfo2.Name + ".assetbundle");
    //    saveFile = saveFile + "/" + fileInfo2.Name + ".assetbundle";
    //    if (BuildPipeline.BuildAssetBundle(null, objsarray, saveFile, BuildAssetBundleOptions.CollectDependencies | BuildAssetBundleOptions.CompleteAssets, BuildTarget.Android))
    //    {
    //        //AssetDatabase.Refresh();
    //    }
    //    else
    //    {
    //        Debug.LogError("资源打包失败：" + name);
    //    }
    //}


    ///// 删除文件夹及其内容
    //   /// </summary>
    //   /// <param name="dir"></param>
    //   public static void DeleteFolder(string dir)
    //   {
    //       foreach (string d in Directory.GetFileSystemEntries(dir))
    //       {
    //           if (File.Exists(d))
    //           {
    //               FileInfo fi = new FileInfo(d);
    //               if (fi.Attributes.ToString().IndexOf("ReadOnly") != -1)
    //                   fi.Attributes = FileAttributes.Normal;
    //               File.Delete(d);//直接删除其中的文件  
    //           }
    //           else
    //               DeleteFolder(d);////递归删除子文件夹
    //           Directory.Delete(d);
    //       }
    //   }



}