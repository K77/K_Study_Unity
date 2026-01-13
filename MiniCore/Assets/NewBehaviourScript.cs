using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using Unity.UOS.CloudSave;
using Unity.UOS.CloudSave.Exception;
using UnityEngine;

public class NewBehaviourScript : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        InitSDK();
    }

    private async Task InitSDK()
    {
        try
        {
            await CloudSaveSDK.InitializeAsync();
        }
        catch (CloudSaveClientException e)
        {
            Debug.LogErrorFormat($"failed to initialize sdk, clientEx: {e}");
            throw;
        }
        catch (CloudSaveServerException e)
        {
            Debug.LogErrorFormat($"failed to initialize sdk, serverEx: {e}");
            throw;
        }
        Debug.Log("adsfasdf");
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
