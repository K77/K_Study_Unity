using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class MyEncode
{
     public static byte GetHashByte(string str)
     {
         int b = 8911;
         int a = 345123;
         int hash = 0;
    
         int count;
         char[] bitarray = str.ToCharArray();
         count = bitarray.Length;
         while (count >0)
         {
             hash = hash * a + (bitarray[bitarray.Length - count]);
             a *= b;
             count--;
         }
  
         return (byte)(hash);
     }

     public static void EncodeFile(string inPath, string outPath, string group)
     {
         Debug.Log(group + "       " + inPath + " ===>>> " + outPath);
         
         FileStream inStream = new FileStream(inPath, FileMode.Open, FileAccess.Read);
         FileStream outStream = new AbFileStream(outPath,GetHashByte(group), FileMode.Create, FileAccess.Write);

         int bufferSize = 1024;
         byte[] bytes = new byte[bufferSize];
         int bytesRead = 0;
         while ((bytesRead = inStream.Read(bytes, 0, bufferSize)) > 0)
         {
             outStream.Write(bytes, 0, bytesRead);
         }
         
         inStream.Close();
         outStream.Close();
     }
}
