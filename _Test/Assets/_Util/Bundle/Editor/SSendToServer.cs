//using UnityEngine;
//using System.Collections;
//using Aliyun.OSS;
//using Aliyun.OSS.Util;
//using System.IO;

//namespace Mysky.SkyBundle
//{
//    public class SSendToServer
//    {
//        private const string m_endpoint = "";
//        private const string m_accessKeyId = "";
//        private const string m_accessKeySecret = "";

//        /// <summary>
//        /// 
//        /// </summary>
//        /// <param name="fileToUpload">your local file path</param>
//        public static void Start(string fileToUpload)
//        {
//            var client = new OssClient(m_endpoint, m_accessKeyId, m_accessKeySecret);
//            try
//            {
//                string md5;
//                using (var fs = File.Open(fileToUpload, FileMode.Open)) 
//                {
//                    md5 = OssUtils.ComputeContentMd5(fs, fs.Length);
//                }
//                var objectMeta = new ObjectMetadata
//                {
//                    ContentMd5 = md5
//                };
//                //client.PutObject(bucketName, key, fileToUpload, objectMeta);    
//                Debug.LogError("Put object succeeded");
//            }
//            catch (System.Exception ex)
//            {
//                Debug.LogErrorFormat("Put object failed, {0}", ex.ToString());
//            }
//        }
//    }
//}
