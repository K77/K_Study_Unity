package com.kkk.android;

import android.app.Activity;
import android.app.Application;
import android.content.Context;
import android.os.Bundle;
import android.os.Handler;
import java.util.logging.Logger;
import java.lang.reflect.Method;
import java.lang.reflect.InvocationTargetException;


import java.io.IOException;
import java.util.HashMap;
import java.util.Map;
import java.util.List;
import android.util.Log;
import android.telephony.TelephonyManager;
import android.telephony.SubscriptionManager;
import android.telephony.SubscriptionInfo;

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
        sBaseContext = this;
        Log.e("KKK", "BaseApplication onCreate: ");
        
        UMeng.Init();
        Log.d("kkk", "um finish");

//        Map<String, String> music = new HashMap<String, String>();
//        music.put("manual", "start");//自定义参数：音乐类型，值：流行
//        HitPoint("CGInterstitial", music);
    }
    
//    public static void HitPoint(String id,Map<String, String> map){
//        UMGameAgent.onEvent(sBaseContext,id,map);
//        Log.d("kkk", "um finish");
//    }
}