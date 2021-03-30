package com.kkk.android;

import android.app.Activity;
import android.app.Application;
import android.content.Context;
import android.os.Bundle;
import android.os.Handler;


import java.io.IOException;
import java.util.HashMap;
import java.util.Map;
import android.util.Log;

public class BaseApplication extends Application {
//    private static final String TAG = "-->>";
//    private String mMainActivityName = ".UnityPlayerActivity";

    private static Context sBaseContext;
    public static Context getContext() {
        return sBaseContext;
    }
//    @Override
//    protected void attachBaseContext(Context base) {
//        super.attachBaseContext(base);
//        sBaseContext = base;
//        Log.e("KKK", "BaseApplication attachBaseContext: ");
//    }
        
    @Override
    public void onCreate() {
        super.onCreate();
        Log.e("KKK", "BaseApplication onCreate: ");
    }
}
