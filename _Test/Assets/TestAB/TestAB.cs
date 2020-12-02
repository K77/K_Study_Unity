using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;

//方案一：DownloadHandlerFile下载，然后用fileStreaming解码，加载
//方案二：普通DownloadHandler下载，loadFromMem加载
//方案不靠谱：WWW加载，loadFromMem加载
//

public class TestAB : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
//        DownloadHandlerFile
//        DownloadHandlerAssetBundle
    }

    // Update is called once per frame
    void Update()
    {
        
    }
//    FileStream fileStream = new AbFileStream(pictureMeta.GetPakAssetBundleFullPath(),
//            PaintUtils.GetHashByte(pictureMeta.GetID()), FileMode.Open, FileAccess.Read);
//
//        if (_cancel)
//    {
//        fileStream.Close();
//        yield break;
//    }
//
//    var requestOutline = AssetBundle.LoadFromStreamAsync(fileStream);
//    yield return requestOutline;
}