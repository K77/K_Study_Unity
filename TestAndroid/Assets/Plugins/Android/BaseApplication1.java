//package com.mflib.base;
//
//import android.app.Activity;
//import android.app.Application;
//import android.content.Context;
//import android.os.Bundle;
//import android.os.Handler;
//import androidx.multidex.MultiDex;
//
//
//import java.io.IOException;
//import java.util.HashMap;
//import java.util.Map;
//
//public class BaseApplication1 extends Application {
//    private static final String TAG = "-->>";
//    private String mMainActivityName = ".UnityPlayerActivity";
//    private final Map<String, String> mAdActivityList = new HashMap<>();
//    private static int sOnStartActivityCount;
//    private static int sOnStopActivityCount;
//    private static boolean sIsMainActivityShowing;
//    private static String sCurrentTopActivity;
//
//    private static ILifecycleListener mLifecycleListener;
//
//    private static String sGoogleAdvertisingId = "unknown";
//
//    private static Context sBaseContext;
//
//    public static Context getContext() {
//        return sBaseContext;
//    }
//
//    @Override
//    protected void attachBaseContext(Context base) {
//        super.attachBaseContext(base);
//        MultiDex.install(this);
//        sBaseContext = base;
//    }
//
//    @Override
//    public void onCreate() {
//        super.onCreate();
//        //mopub
//        mAdActivityList.put("com.mopub.mobileads.MoPubActivity", "mopub");
//        mAdActivityList.put("com.mopub.mobileads.MraidActivity", "mopub");
//        mAdActivityList.put("com.mopub.common.MoPubBrowser", "mopub");
//        mAdActivityList.put("com.mopub.mobileads.MraidVideoPlayerActivity", "mopub");
//        mAdActivityList.put("com.mopub.mobileads.RewardedMraidActivity", "mopub");
//        mAdActivityList.put("com.mopub.common.privacy.ConsentDialogActivity", "mopub");
//        //google
//        mAdActivityList.put("com.google.android.gms.ads.AdActivity", "google");
//        //applovin
//        mAdActivityList.put("com.applovin.adview.AppLovinInterstitialActivity", "applovin");
//        mAdActivityList.put("com.applovin.adview.AppLovinConfirmationActivity", "applovin");
//        //facebook
//        mAdActivityList.put("com.facebook.ads.AudienceNetworkActivity", "facebook");
//        //ironsource
//        mAdActivityList.put("com.ironsource.sdk.controller.ControllerActivity", "ironsource");
//        mAdActivityList.put("com.ironsource.sdk.controller.InterstitialActivity", "ironsource");
//        mAdActivityList.put("com.ironsource.sdk.controller.OpenUrlActivity", "ironsource");
//        //tapjoy
//        mAdActivityList.put("com.tapjoy.TJAdUnitActivity", "tapjoy");
//        mAdActivityList.put("com.tapjoy.mraid.view.ActionHandler", "tapjoy");
//        mAdActivityList.put("com.tapjoy.mraid.view.Browser", "tapjoy");
//        mAdActivityList.put("com.tapjoy.TJContentActivity", "tapjoy");
//        //unity ad
//        mAdActivityList.put("com.unity3d.ads.android.view.UnityAdsFullscreenActivity", "unity");
//        mAdActivityList.put("com.unity3d.services.ads.adunit.AdUnitActivity", "unity");
//
//        registerActivityLifecycleCallbacks(new ActivityLifecycleCallbacks() {
//            @Override
//            public void onActivityCreated(Activity activity, Bundle savedInstanceState) {
//            }
//
//            @Override
//            public void onActivityStarted(Activity activity) {
//                sOnStartActivityCount++;
//                String activityName = activity.getLocalClassName();
//                sCurrentTopActivity = activityName;
//                if (activityName.contains(mMainActivityName)) {
//                    sIsMainActivityShowing = true;
//                    onMainActivityStart();
//                } else {
//                    if (mAdActivityList.containsKey(activityName)) {
//                        onAdActivityStart(activityName);
//                    } else {
//                        onAdActivityStart(activityName);
//                    }
//                }
//
//                if (sOnStartActivityCount == 1) {
//                    onMainActivityFirstStart();
//                } else if (sOnStartActivityCount - sOnStopActivityCount == 1) {
//                    onApplicationFromBackgroundToForeground(sCurrentTopActivity);
//                }
//            }
//
//            @Override
//            public void onActivityResumed(Activity activity) {
//
//            }
//
//            @Override
//            public void onActivityPaused(Activity activity) {
//            }
//
//            @Override
//            public void onActivityStopped(Activity activity) {
//                sOnStopActivityCount++;
//                String activityName = activity.getLocalClassName();
//                if (activityName.contains(mMainActivityName)) {
//                    sIsMainActivityShowing = false;
//                    onMainActivityStop();
//                } else {
//                    if (mAdActivityList.containsKey(activityName)) {
//                        onAdActivityStop(activityName);
//                    } else {
//                        onAdActivityStop(activityName);
//                    }
//                }
//
//                if (sOnStartActivityCount == sOnStopActivityCount) {
//                    onApplicationFromForegroundToBackground(sCurrentTopActivity);
//                }
//            }
//
//            @Override
//            public void onActivitySaveInstanceState(Activity activity, Bundle outState) {
//
//            }
//
//            @Override
//            public void onActivityDestroyed(Activity activity) {
//
//            }
//        });
//
//        getGoogleAdInfo();
//    }
//
//    private void onMainActivityFirstStart() {
//        if (mLifecycleListener != null) {
//            runInThread(() -> {
//                if (mLifecycleListener != null) {
//                    mLifecycleListener.onMainActivityFirstStart();
//                }
//            });
//        }
//    }
//
//    private void onMainActivityStart() {
//        if (mLifecycleListener != null) {
//            runInThread(() -> {
//                if (mLifecycleListener != null) {
//                    mLifecycleListener.onMainActivityStart();
//                }
//            });
//        }
//    }
//
//    private void onMainActivityStop() {
//        if (mLifecycleListener != null) {
//            runInThread(() -> {
//                if (mLifecycleListener != null) {
//                    mLifecycleListener.onMainActivityStop();
//                }
//            });
//        }
//    }
//
//    private void onAdActivityStart(String activityName) {
//        if (mLifecycleListener != null) {
//            runInThread(() -> {
//                if (mLifecycleListener != null) {
//                    mLifecycleListener.onAdActivityStart(activityName);
//                }
//            });
//        }
//    }
//
//    private void onAdActivityStop(String activityName) {
//        if (mLifecycleListener != null) {
//            runInThread(() -> {
//                if (mLifecycleListener != null) {
//                    mLifecycleListener.onAdActivityStop(activityName);
//                }
//            });
//        }
//    }
//
//    private void onApplicationFromBackgroundToForeground(String currentActivity) {
//        new Handler().postDelayed(() -> {
//            if (mLifecycleListener != null) {
//                new Thread(() -> {
//                    if (mLifecycleListener != null) {
//                        mLifecycleListener.onApplicationFromBackgroundToForeground(sCurrentTopActivity);
//                    }
//                }).start();
//            }
//        }, 150);
//    }
//
//    private void onApplicationFromForegroundToBackground(String currentActivity) {
//        if (mLifecycleListener != null) {
//            runInThread(() -> {
//                if (mLifecycleListener != null) {
//                    mLifecycleListener.onApplicationFromForegroundToBackground(currentActivity);
//                }
//            });
//        }
//    }
//
//    public static boolean isOnForeground() {
//        return sOnStartActivityCount > sOnStopActivityCount;
//    }
//
//    public static boolean isMainActivityShowing() {
//        return sIsMainActivityShowing;
//    }
//
//    public static void setApplicationLifecycleListener(ILifecycleListener listener) {
//        mLifecycleListener = listener;
//    }
//
//    private void runInThread(Runnable runnable) {
//        Thread thread = new Thread(runnable);
//        thread.start();
//    }
//
//    public void getGoogleAdInfo() {
//
//    }
//
//    public static String getGoogleAdvertisingId() {
//        return sGoogleAdvertisingId;
//    }
//}
