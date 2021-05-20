package com.kkk.android;

import android.util.Log;
import androidx.annotation.NonNull;

import com.umeng.analytics.MobclickAgent;
import com.umeng.commonsdk.UMConfigure;

import java.util.HashMap;

public class UMeng {
    private static String TAG = "UMengLog";

    
    
    public static void PreInit(){
        UMConfigure.preInit(BaseApplication.getContext(),"6030865fd57fee40b0b71081","umeng");
                            Log.d(TAG, "PreInit umeng");

    }
    
    public static void InitFromUnity() {
        ActivityUnity.currentActivity.runOnUiThread(
                new Runnable() {
                    @Override
                    public void run() {
                        Init();
                    }
                });
    }
    private static boolean InitFlag = false;
    public static void Init() {
        if (InitFlag) {
            return;
        }
                    Log.d(TAG, "Init umeng");

        InitFlag = true;
        String key = "6030865fd57fee40b0b71081";
        UMConfigure.setLogEnabled(false);
        UMConfigure.init(BaseApplication.getContext(), key, "umeng", UMConfigure.DEVICE_TYPE_PHONE, null);
        UMConfigure.setProcessEvent(true);
        MobclickAgent.setPageCollectionMode(MobclickAgent.PageMode.AUTO);
    }

    
    public static void LogEvent(@NonNull String eventId, HashMap<String, String> map) {
        if (eventId.equals("")) {
            Log.e(TAG, "eventId is empty");
            return;
        }

        if (map == null) {
            MobclickAgent.onEvent(BaseApplication.getContext(), eventId);
        } else {
            MobclickAgent.onEvent(BaseApplication.getContext(), eventId, map);
        }
    }
}
