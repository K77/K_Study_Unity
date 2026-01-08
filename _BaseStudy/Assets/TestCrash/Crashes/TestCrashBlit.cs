using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TestCrashBlit : _BaseCrash
{
    public RawImage image;
    public override void DoCrash()
    {
        image = gameObject.GetComponent<RawImage>();
        if (image == null)
        {
            image = gameObject.AddComponent<RawImage>();
        }
        RenderTexture frameBuffer = new RenderTexture(1024,1024,1024);//RenderTexture.GetTemporary(1024,1024);
//        RenderTexture.active = frameBuffer;
        Graphics.Blit(null, frameBuffer);
        
        var readbackBuffer = new Texture2D(1024,1024);

        readbackBuffer.ReadPixels(new Rect(0, 0, frameBuffer.width, frameBuffer.height), 0, 0, false);
        RenderTexture.active = null;
        
        
        
//        Utils.ForceCrash(ForcedCrashCategory.Abort);

    }
}