package com.kkk.android;


import android.os.Bundle;
import android.util.Log;

public class ActivityUnity extends com.unity3d.player.UnityPlayerActivity
{
    public static ActivityUnity currentActivity = null;

    @Override
    protected void onCreate(Bundle bundle) {
        super.onCreate(bundle);
        currentActivity = this;
        Log.e("KKK", "ActivityUnity onCreate: ");
        
        
    }

}
