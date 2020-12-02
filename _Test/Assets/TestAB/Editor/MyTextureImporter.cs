using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.Tracing;
using System.IO;
using UnityEngine;
using UnityEditor;
using Object = UnityEngine.Object;

public class MyTextureImporter
{
    [MenuItem("Tools/批量导出AssetBundle_a")]
    public static void ImportMyTextureFolder()
    {

        string path = EditorUtility.OpenFolderPanel(
            @"选择目录",
            "~/",
            "");

        Debug.Log(path);
        if (string.IsNullOrEmpty(path))
            return;
        
        string inDir = path + "/App文件";
        string outDir = path + "/打包文件";
        
        if (Directory.Exists(inDir) &&
            Directory.Exists(outDir))
            ImportAndBuildFolder(inDir, outDir);
    }
    [MenuItem("Tools/批量导出AssetBundle_i")]
    public static void ImportMyTextureFolderIOS()
    {

        string path = EditorUtility.OpenFolderPanel(
            @"选择目录",
            "~/",
            "");

        Debug.Log(path);
        if (string.IsNullOrEmpty(path))
            return;
        
        string inDir = path + "/App文件";
        string outDir = path + "/打包文件";
        
        if (Directory.Exists(inDir) &&
            Directory.Exists(outDir))
            ImportAndBuildFolder(inDir, outDir,BuildTarget.iOS);
    }
    [MenuItem("Tools/批量导出AssetBundle_all")]
    public static void ImportMyTextureFolderAll()
    {
        string path = EditorUtility.OpenFolderPanel(
            @"选择目录",
            "~/",
            "");

        Debug.Log(path);
        if (string.IsNullOrEmpty(path))
            return;
        
        string inDir = path + "/App文件";
        string outDir = path + "/打包文件";

        if (Directory.Exists(inDir) && Directory.Exists(outDir))
        {
            ImportAndBuildFolder(inDir, outDir,BuildTarget.iOS);
            GC.Collect();
            Resources.UnloadUnusedAssets();
            ImportAndBuildFolder(inDir, outDir,BuildTarget.Android);
        }

        
    }
    public static void ImportAndBuildFolder(string inFolder, string outFolder,BuildTarget target = BuildTarget.Android)
    {
        if (string.IsNullOrEmpty(inFolder) ||
            string.IsNullOrEmpty(outFolder))
            return;

        string TMP_ASSET_DIR = Application.dataPath + "/tmp/";
        string BUNDLE_DIR = Application.dataPath + "/bundle/";

        
        // 删除图片
        if (Directory.Exists(TMP_ASSET_DIR))
            Directory.Delete(TMP_ASSET_DIR, true);
        
        // 删除Bundle
        if (Directory.Exists(BUNDLE_DIR))
            Directory.Delete(BUNDLE_DIR, true);
        Directory.CreateDirectory(BUNDLE_DIR);
//        EditorUserBuildSettings.SwitchActiveBuildTarget(BuildPipeline.GetBuildTargetGroup(BuildTarget.Android), BuildTarget.Android);
        EditorUserBuildSettings.SwitchActiveBuildTarget(BuildPipeline.GetBuildTargetGroup(BuildTarget.iOS), target);
        DirectoryCopy(inFolder, TMP_ASSET_DIR, true);
        AssetDatabase.Refresh();

        List<string> folderNames = new List<string>(10240);
        GetAllDirectorys(new DirectoryInfo(TMP_ASSET_DIR), folderNames);

        List<AssetBundleBuild> abbs = new List<AssetBundleBuild>(10240);
        for (int i = 0; i < folderNames.Count; ++i)
        {
            Debug.Log(folderNames[i]);
            abbs.Add(GetAssetBundleBuilds(folderNames[i]));
        }
        
//        BuildBundles(BUNDLE_DIR, outFolder, abbs, BuildTarget.Android);
//        EditorUserBuildSettings.SwitchActiveBuildTarget(BuildPipeline.GetBuildTargetGroup(BuildTarget.iOS), BuildTarget.iOS);
        BuildBundles(BUNDLE_DIR, outFolder, abbs, target);
    }

    private static int oneTimeCount = 60;
    private static void BuildBundles(string bundleDir, string outFolder, List<AssetBundleBuild> assetBundleBuilds, BuildTarget buildTarget)
    {
//        EditorUserBuildSettings.SwitchActiveBuildTarget(BuildPipeline.GetBuildTargetGroup(buildTarget), buildTarget);
        
        Debug.Log($" ===> build bundle : Target {buildTarget.ToString()}");
        while (assetBundleBuilds.Count>0)
        {
            int count = assetBundleBuilds.Count > oneTimeCount ? oneTimeCount : assetBundleBuilds.Count;
            AssetBundleBuild[] arr = new AssetBundleBuild[count];
            Array.Copy(assetBundleBuilds.ToArray(), 0, arr, 0, count);
            assetBundleBuilds.RemoveRange(0,count);
            var manifest = BuildPipeline.BuildAssetBundles(bundleDir, arr, BuildAssetBundleOptions.None, buildTarget);
//        }
//        for (int i = 0; i < assetBundleBuilds.Count; i++)
//        {
//            Debug.Log($" ===> build bundle : {assetBundleBuilds[i].assetBundleName}");
//
//            // build ios
//            var manifest = BuildPipeline.BuildAssetBundles(
//                bundleDir, new []{assetBundleBuilds[i]}, BuildAssetBundleOptions.None, buildTarget);
//            BuildPipeline.BuildAssetBundles(bundleDir, BuildAssetBundleOptions.None,BuildTarget.iOS);
            // copy to out folder
            var bundles = manifest.GetAllAssetBundles();
            foreach (var t in bundles)
            {
                string bundlePath = bundleDir + t;
                string targetPath = outFolder + "/" + t + (buildTarget == BuildTarget.Android ? "_a" : "_i");

                string fileName = Path.GetFileName(targetPath);
                string targetFolder = targetPath.Substring(0, targetPath.Length - fileName.Length);
                if (!Directory.Exists(targetFolder))
                    Directory.CreateDirectory(targetFolder);
            
                // File.Copy(bundlePath, targetPath, true);
                int nPos = fileName.IndexOf('_');
                MyEncode.EncodeFile(bundlePath, targetPath, fileName.Substring(0, nPos));
            }
        }
    }

    private static void DirectoryCopy(string sourceDirName, string destDirName, bool copySubDirs)
    {
        // Get the subdirectories for the specified directory.
        DirectoryInfo dir = new DirectoryInfo(sourceDirName);

        if (!dir.Exists)
        {
            throw new DirectoryNotFoundException(
                "Source directory does not exist or could not be found: "
                + sourceDirName);
        }

        DirectoryInfo[] dirs = dir.GetDirectories();
        // If the destination directory doesn't exist, create it.
        if (!Directory.Exists(destDirName))
        {
            Directory.CreateDirectory(destDirName);
        }

        // Get the files in the directory and copy them to the new location.
        FileInfo[] files = dir.GetFiles();
        foreach (FileInfo file in files)
        {
            string temppath = Path.Combine(destDirName, file.Name);
            file.CopyTo(temppath, false);
        }

        // If copying subdirectories, copy them and their contents to new location.
        if (copySubDirs)
        {
            foreach (DirectoryInfo subdir in dirs)
            {
                string temppath = Path.Combine(destDirName, subdir.Name);
                DirectoryCopy(subdir.FullName, temppath, copySubDirs);
            }
        }
    }

    private static void GetAllDirectorys(DirectoryInfo folder, List<string> retNames)
    {
        DirectoryInfo[] infos = folder.GetDirectories();

        if (infos.Length == 0)
            retNames.Add(folder.FullName);
        else
        {
            for (int i = 0; i < infos.Length; ++i)
            {
                GetAllDirectorys(infos[i], retNames);
            }
        }
    }

    private static AssetBundleBuild GetAssetBundleBuilds(string folder)
    {
        AssetBundleBuild abb = new AssetBundleBuild();
        DirectoryInfo info = new DirectoryInfo(folder);
        FileInfo []fileInfos = info.GetFiles("*.png");

        string[] assetNames = new string[fileInfos.Length];
        string[] addressNames = new string[fileInfos.Length];
        
        int prefixLength = Application.dataPath.Length;
        abb.assetBundleName = info.FullName.Substring(prefixLength + 5) + "/" + info.Name;
        for (int i = 0; i < fileInfos.Length; ++i)
        {
            FileInfo fileInfo = fileInfos[i];
            string fileName = fileInfo.Name;
            addressNames[i] = fileName.Substring(0, fileName.Length - 4);
            assetNames[i] = "Assets" + fileInfo.FullName.Substring(
                prefixLength,
                fileInfo.FullName.Length - prefixLength);
        }

        abb.assetNames = assetNames;
        abb.addressableNames = addressNames;

        return abb;
    }
}
