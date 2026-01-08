using System.Collections;
using System.Collections.Generic;
using NatSuite.Recorders;
using NatSuite.Recorders.Clocks;
using NatSuite.Recorders.Inputs;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;

public class TestTexture : MonoBehaviour
{
    public RawImage image;
    public RawImage image1;
    public Texture texture;
    public RawImage rawImage;
    
    private RenderTexture rt;
    // Start is called before the first frame update
    void Start()
    {
    }
    private void OnGUI()
    {
        if (GUI.Button(new Rect(20, 20, 80, 44), "start"))
        {
            StartRecording();
        }
        
        if (GUI.Button(new Rect(20, 70, 80, 44), "stop"))
        {
            StopRecording();
        }
        
        if (GUI.Button(new Rect(20, 120, 80, 44), "Point"))
        {
            rawImage.texture.filterMode = FilterMode.Point;
        }
        
        if (GUI.Button(new Rect(20, 170, 80, 44), "Bilinear"))
        {
            rawImage.texture.filterMode = FilterMode.Bilinear;
        }
        if (GUI.Button(new Rect(20, 220, 80, 44), "Trilinear"))
        {
            rawImage.texture.filterMode = FilterMode.Trilinear;
        }
    }
    
    private IMediaRecorder recorder;
    private RealtimeClock clock;
    private bool recording = false;
    public void StartRecording ()
    {
        recording = true;
        // Start recording
        var frameRate = 30;
        clock = new RealtimeClock();
        recorder = new MP4Recorder(512, 512, frameRate);
        // Create recording inputs
        // Unmute microphone
//        microphoneSource.mute = true;
    }

    public async void StopRecording ()
    {
        recording = false;
        // Mute microphone
//        microphoneSource.mute = true;
        // Stop recording
        var path = await recorder.FinishWriting();
        // Playback recording
        Debug.Log($"Saved recording to: {path}");
        var prefix = Application.platform == RuntimePlatform.IPhonePlayer ? "file://" : "";
        Handheld.PlayFullScreenMovie($"{prefix}{path}");
    }
    // Update is called once per frame
    void Update()
    {
        RenderTexture temp = 
            RenderTexture.GetTemporary(512, 512, 
                0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.Linear);
        Graphics.Blit(image.texture, temp,image.material);
        
        Texture2D t = new Texture2D(512, 512);
        RenderTexture.active = temp;
        t.ReadPixels(new Rect(0, 0, 512, 512), 0, 0);
        RenderTexture.active = null;
        if (recorder!=null && recording)
        {
            recorder.CommitFrame(t.GetPixels32(),clock.timestamp);
        }

//        if (recorder!=null && recording)
//        AsyncGPUReadback.Request(temp, 0, request => {
//            // Once complete, access the data container
//            var nativeArray = request.GetData<byte>();
//            // And commit the pixel buffer
//            recorder.CommitFrame(nativeArray.ToArray(),clock.timestamp);
//        });
    }
}
