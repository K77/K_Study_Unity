using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TestCrashMem : _BaseCrash
{
    public override void DoCrash()
    {
        for (int i = 0; i < 400; i++)
        {
            var tex2d = new Texture2D(1024,1024);
        }
    }
}
