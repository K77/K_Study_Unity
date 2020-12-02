using System.Collections;
using UnityEngine;
using UnityEngine.Networking;

public class TestScript : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        // DoBaseLoad();
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            DoBaseLoad();
            StartCoroutine(LoadAssetBundle("file://" + Application.streamingAssetsPath + "/Test/Page1", "Page1.prefab",
                OpenPage));
        }

        if (Input.GetKeyDown(KeyCode.A))
        {
            // DoBaseLoad();
            StartCoroutine(LoadAssetBundle("file://" + Application.streamingAssetsPath + "/Test/Page2", "Page2.prefab",
                OpenPage));
        }
        
        if (Input.GetKeyDown(KeyCode.B))
        { 
            DoBaseLoad();
//            StartCoroutine(LoadAssetBundle("file://" + Application.streamingAssetsPath + "/Test/Page2", "Page2.prefab",
//                OpenPage));
        }
    }

    private void DoBaseLoad()
    {
        StartCoroutine(LoadAssetBundle("file://" + Application.streamingAssetsPath + "/Test/commonatlas",null,null,true));
        StartCoroutine(LoadAssetBundle("file://" + Application.streamingAssetsPath + "/Test/settingatlas",null,null,true));
    }

    IEnumerator LoadAssetBundle(string uri, string objName = null, System.Action<Object> action = null,bool destory = false)
    {
        Debug.Log("uri: " + uri);
        UnityWebRequest request = UnityWebRequestAssetBundle.GetAssetBundle(uri);
        yield return request.SendWebRequest();
        AssetBundle assetBundle = DownloadHandlerAssetBundle.GetContent(request);
        string tempName = "";
        if (objName != null)
        {
            AssetBundleRequest assetBundleRequest = assetBundle.LoadAssetAsync(objName, typeof(Object));
            yield return assetBundleRequest;
            tempName = assetBundleRequest.asset.name;
            Debug.Log(tempName);
            action?.Invoke(assetBundleRequest.asset);
        }
        yield return new WaitForSeconds(5);
        if (destory)
        {
//            AssetBundle.UnloadAllAssetBundles(false);
            assetBundle.Unload(false);
//            Resources.UnloadUnusedAssets();
            Debug.Log("unload" + tempName);
        }
    }

    private void OpenPage(Object obj)
    {
        var o = obj as GameObject;
        if (o != null)
        {
            Instantiate(o, this.transform);
        }
    }
}