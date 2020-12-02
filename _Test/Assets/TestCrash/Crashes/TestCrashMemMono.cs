using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TestCrashMemMono : _BaseCrash
{
    public override void DoCrash()
    {
        long tmp = 1000 * 1000 * 1000;
        long gcSize = 4 * tmp;
        char[] arrChar = new char[gcSize];
        arrChar[gcSize-1] = 'a';
    }
}