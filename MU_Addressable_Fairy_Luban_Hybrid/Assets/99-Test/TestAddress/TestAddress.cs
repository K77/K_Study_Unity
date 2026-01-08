using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;
using Random = UnityEngine.Random;

using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.ResourceManagement.ResourceProviders;
using UnityEngine.SceneManagement;

public class TestAddress : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        Debug.Log(Application.persistentDataPath);   
    }

    // Update is called once per frame
    void Update()
    {
        // Debug.Log("asdfdsf");
    }

    private void OnGUI()
    {
        // if (GUILayout.Button("Instantiate from local"))
        // {
        //     Addressables.InstantiateAsync("Cube1", Random.insideUnitSphere * 3,Quaternion.identity);
        //     // Addressables.InstantiateAsync<GameObject>("Cube1", Random.insideUnitSphere * 3,Quaternion.identity);
        // }
        
        if (GUILayout.Button("Load scene from local"))
        {
            // Addressables.LoadSceneAsync("Scene1", new LoadSceneParameters()
            // {
            //     LoadSceneMode = LoadSceneMode.Single, // 或者使用 Additive 来加载多个场景
            //     ActivateNewScene = true, // 激活新加载的场景
            //     InvisibleReferencedObjects = false // 是否隐藏引用的对象
            // }).Completed += (task) =>
            // {
            //     if (task.Status == AsyncOperationStatus.Succeeded)
            //     {
            //         Debug.Log("Scene loaded successfully.");
            //     }
            //     else if (task.Status == AsyncOperationStatus.Failed)
            //     {
            //         Debug.LogError("Scene failed to load.");
            //     }
            // };
            StartCoroutine(LoadMain());
        }

        
    }
    
    
    IEnumerator LoadMain()
    {
        Debug.Log("start load scene!");
        var handle = Addressables.LoadSceneAsync("Scene1", LoadSceneMode.Single, true);
        // handle.
        handle.Completed  += (obj) =>
        {
            Debug.LogWarning($"Load async scene complete{obj.Status}");
        };

        while (!handle.IsDone)
        {
            // 在此可使用handle.PercentComplete进行进度展示
            yield return null;
        }
    }
}




// public class LoadSceneExample : MonoBehaviour
// {
//     public void LoadSceneAsync(string sceneName)
//     {
//         Addressables.LoadSceneAsync(sceneName, new LoadSceneParameters()
//         {
//             LoadSceneMode = LoadSceneMode.Single, // 或者使用 Additive 来加载多个场景
//             ActivateNewScene = true, // 激活新加载的场景
//             InvisibleReferencedObjects = false // 是否隐藏引用的对象
//         }).Completed += (task) =>
//         {
//             if (task.Status == AsyncOperationStatus.Succeeded)
//             {
//                 Debug.Log("Scene loaded successfully.");
//             }
//             else if (task.Status == AsyncOperationStatus.Failed)
//             {
//                 Debug.LogError("Scene failed to load.");
//             }
//         };
//     }
// }
