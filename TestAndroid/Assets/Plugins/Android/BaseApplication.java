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

import com.umeng.analytics.game.UMGameAgent;
import com.umeng.commonsdk.UMConfigure;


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
        
        UMConfigure.setLogEnabled(true);
        UMConfigure.init(this, "6030865fd57fee40b0b71081", "umeng", UMConfigure.DEVICE_TYPE_PHONE, null);
        UMConfigure.setProcessEvent(true);
        UMGameAgent.setPageCollectionMode(UMGameAgent.PageMode.AUTO);
        Log.d("kkk", "um finish");

        Map<String, String> music = new HashMap<String, String>();
        music.put("manual", "start");//自定义参数：音乐类型，值：流行
        HitPoint("CGInterstitial", music);
    }
    
    public static void InitUmeng(String key){

    }
    
    public static void HitPoint(String id,Map<String, String> map){
        UMGameAgent.onEvent(sBaseContext,id,map);
        Log.d("kkk", "um finish");
    }
        
//    public static void JudgeSIM(Context context) {
//        TelephonyManager tm = (TelephonyManager) context.getSystemService(TELEPHONY_SERVICE);
//        //获取当前SIM卡槽数量
//        int phoneCount = tm.getPhoneCount();
//        //获取当前SIM卡数量
//        int activeSubscriptionInfoCount = SubscriptionManager.from(context).getActiveSubscriptionInfoCount();
//        List<SubscriptionInfo> activeSubscriptionInfoList = SubscriptionManager.from(context).getActiveSubscriptionInfoList();
//        if(activeSubscriptionInfoList == null){
//            return;
//        }
//        for(SubscriptionInfo subInfo : activeSubscriptionInfoList){
//            Log.d("KKK", "sim卡槽位置："+subInfo.getSimSlotIndex());
//            try {
//                Method method = tm.getClass().getMethod("getImei",int.class);
//                String imei = (String) method.invoke(tm,subInfo.getSimSlotIndex());
//                Log.d("KKK", "sim卡imei："+imei);
//            } catch (NoSuchMethodException e) {
//                e.printStackTrace();
//            } catch (IllegalAccessException e) {
//                e.printStackTrace();
//            } catch (InvocationTargetException e) {
//                e.printStackTrace();
//            }
//
//        }
//
//        Log.d("KKK", "卡槽数量：" + phoneCount);
//        Log.d("KKK", "当前SIM卡数量：" + activeSubscriptionInfoCount);
//    }
}