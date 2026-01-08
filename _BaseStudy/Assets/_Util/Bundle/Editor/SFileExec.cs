using UnityEngine;
using UnityEditor;

using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;

namespace Mysky.SkyBundle
{
    public class FileExec
    {

        public FileExec()
        {

        }

        private static void CopyDirectory(DirectoryInfo OldDirectory, DirectoryInfo NewDirectory)
        {
            string NewDirectoryFullName = NewDirectory.FullName + @"\" + OldDirectory.Name;

            if (!Directory.Exists(NewDirectoryFullName))
                Directory.CreateDirectory(NewDirectoryFullName);

            FileInfo[] OldFileAry = OldDirectory.GetFiles();
            foreach (FileInfo aFile in OldFileAry)
                File.Copy(aFile.FullName, NewDirectoryFullName + @"\" + aFile.Name, true);

            DirectoryInfo[] OldDirectoryAry = OldDirectory.GetDirectories();
            foreach (DirectoryInfo aOldDirectory in OldDirectoryAry)
            {
                DirectoryInfo aNewDirectory = new DirectoryInfo(NewDirectoryFullName);
                CopyDirectory(aOldDirectory, aNewDirectory);
            }
        }

        //CopyDirectory
        public static void CopyDirectory(string OldDirectoryStr, string NewDirectoryStr)
        {
            DirectoryInfo OldDirectory = new DirectoryInfo(OldDirectoryStr);
            DirectoryInfo NewDirectory = new DirectoryInfo(NewDirectoryStr);
            FileExec.CopyDirectory(OldDirectory, NewDirectory);
        }

        //DelDirectory
        public static void DelDirectory(string OldDirectoryStr)
        {
            DirectoryInfo OldDirectory = new DirectoryInfo(OldDirectoryStr);
            OldDirectory.Delete(true);
        }

        //CopyDirectory And DelDirectory
        public static void CopyAndDelDirectory(string OldDirectory, string NewDirectory)
        {
            CopyDirectory(OldDirectory, NewDirectory);
            DelDirectory(OldDirectory);
        }

        public static void CreateDirectory(string file)
        {
            if (Directory.Exists(file) == false)//如果不存在就创建file文件夹
            {
                Directory.CreateDirectory(file);
            }
        }

        /// <summary>  
        /// 移动文件夹中的所有文件夹与文件到另一个文件夹  //转载请注明来自 http://www.shang11.com  
        /// </summary>  
        /// <param name="sourcePath">源文件夹</param>  
        /// <param name="destPath">目标文件夹</param>  
        public static void Move(string sourcePath, string destPath)
        {
            if (Directory.Exists(sourcePath))
            {
                if (!Directory.Exists(destPath))
                {
                    //目标目录不存在则创建  
                    try
                    {
                        Directory.CreateDirectory(destPath);
                    }
                    catch (Exception ex)
                    {
                        throw new Exception("创建目标目录失败：" + ex.Message);
                    }
                }
                //获得源文件下所有文件
                List<string> files = new List<string>(Directory.GetFiles(sourcePath));
                files.ForEach(c =>
                {
                    string destFile = Path.Combine(destPath, Path.GetFileName(c));
                    //覆盖模式  
                    if (File.Exists(destFile))
                    {
                        File.Delete(destFile);
                    }
                    File.Move(c, destFile);
                });
                //获得源文件下所有目录文件  
                List<string> folders = new List<string>(Directory.GetDirectories(sourcePath));

                folders.ForEach(c =>
                {
                    string destDir = Path.Combine(destPath, Path.GetFileName(c));
                    //Directory.Move必须要在同一个根目录下移动才有效，不能在不同卷中移动。  
                    //Directory.Move(c, destDir);  

                    //采用递归的方法实现  
                    Move(c, destDir);
                });
            }
            else
            {
                throw new DirectoryNotFoundException("源目录不存在！");
            }
        }

        //public static void Move(string file, string dest)
        //{
        //    if (Directory.Exists(file) && !Directory.Exists(dest))
        //    {
        //        Directory.Move(file,dest);
        //    }
        //    else
        //    {
        //        Debug.LogError("要拷贝的文件不存在或者目标文件路径已经存在");
        //    }
        //}
    }
}