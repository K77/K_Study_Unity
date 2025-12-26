using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Main : MonoBehaviour
{
    private static Main Ins;
    public PlayerCtr playerCtr;
    // Start is called before the first frame update
    void Start()
    {
        Ins = this;
        Application.targetFrameRate = 30;
        Application.runInBackground = false;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public static Main GetIns()
    {
        return Ins;
    }
}
