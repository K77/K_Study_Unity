using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

public class TestUnload : MonoBehaviour
{
    public RawImage rawImage;
    // Start is called before the first frame update
    void Start()
    {
        var vert = new UIVertex();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    IEnumerator downTexture()
    {
        string downUrl = "file://"+Application.streamingAssetsPath + "/blend0.png";
        using (UnityWebRequest request = UnityWebRequestTexture.GetTexture(downUrl))
        {
            yield return request.SendWebRequest();
            
            var tex = (request.downloadHandler as DownloadHandlerTexture)?.texture;
            if (request.error != null || tex == null)
            {
                yield break;
            }

            rawImage.texture = tex;
        }
    }

    private void OnGUI()
    {
        if (GUI.Button(new Rect(0,0,200,100), "load texture2d"))
        {
            StartCoroutine(downTexture());
        }
        if (GUI.Button(new Rect(0,200,200,100), "nihao"))
        {
            var tex = rawImage.texture;
            if (tex == null)
            {
                return;
            }
            Destroy(rawImage.texture);
//            Resources.UnloadUnusedAssets();
        }
        return;
        if (GUI.Button(new Rect(0,400,200,100), "nihao"))
        {
            Debug.Log("~~~~~~~");
            var tex = rawImage.texture;
            if (tex == null)
            {
                return;
            }

            var ma = rawImage.material;
            GameObject.DestroyImmediate(rawImage);
            ma.mainTexture = null;
            GC.Collect();
            Resources.UnloadUnusedAssets();
        }
    }
}