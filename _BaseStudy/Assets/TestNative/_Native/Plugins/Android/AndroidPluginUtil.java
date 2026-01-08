package wonder.city.unity.wkandroid;

import android.content.Context;
import android.content.Intent;
import android.content.ComponentName;
import android.content.SharedPreferences;
import android.content.pm.ShortcutInfo;
import android.content.pm.ShortcutManager;
import android.app.PendingIntent;

import android.graphics.drawable.BitmapDrawable;
import android.graphics.drawable.Drawable;
import android.graphics.drawable.Icon;

import android.graphics.BitmapFactory;
import android.net.wifi.WifiInfo;
import android.net.wifi.WifiManager;
import android.telephony.TelephonyManager;
import android.text.TextUtils;
import android.util.Log;
import android.os.Build;
import com.kkk.testUI.R;

import android.os.Vibrator;
import android.os.VibrationEffect;
import static android.content.Context.VIBRATOR_SERVICE;

import com.unity3d.player.UnityPlayer;

public class AndroidPluginUtil {
    private static String packageName = "com.kkk.testUI";
    private static final String FILE_SHORTCUT = "FILE_SHORTCUT";
    private static final String KEY_SHORTCUT = "KEY_SHORTCUT";
    private static WifiManager wifi;
    public static String GetBSSID()
    {
        if(wifi==null) {
            wifi = (WifiManager) UnityPlayer.currentActivity.getApplicationContext().getSystemService(Context.WIFI_SERVICE);
        }

        if(wifi == null)
        {
            return "";
        }

        WifiInfo wifiInfo = wifi.getConnectionInfo();
        String bssid = wifiInfo.getBSSID();
        return (bssid!=null)?bssid:"";
    }

    public static String GetMcc()
    {
        TelephonyManager tel = (TelephonyManager) UnityPlayer.currentActivity.getSystemService(Context.TELEPHONY_SERVICE);
        String networkOperator = "";

        if(tel == null)
        {
            //Log.e(AndroidPluginUtil.class.toString(), "Cannot get mcc");
            return networkOperator;
        }
        networkOperator = tel.getNetworkOperator();

       // Log.e(AndroidPluginUtil.class.toString(), "Cannot get mcc");

        if (!TextUtils.isEmpty(networkOperator)) {
            return networkOperator.substring(0, 3);
        } else {
            //Log.e(AndroidPluginUtil.class.toString(), "Cannot get mcc");
            return networkOperator;
        }
    }

    public static String GetSimCountryIso()
    {
        TelephonyManager tel = (TelephonyManager) UnityPlayer.currentActivity.getSystemService(Context.TELEPHONY_SERVICE);
        String CountryCode = "";

        if(tel == null)
        {
            return CountryCode;
        }
        CountryCode = tel.getSimCountryIso();

        Log.e(AndroidPluginUtil.class.toString(), "Cannot get country iso code");

        return CountryCode;
    }

    public static void FinishByAndroid() {
        UnityPlayer.currentActivity.moveTaskToBack(true);
    }

//    public static void InitShortcut()
//    {
//        Context context = UnityPlayer.currentActivity.getApplicationContext();

//        if (context == null || getShortCutTag(context)) {
//            return;
//        }
//
//        if (android.os.Build.VERSION.SDK_INT >= Build.VERSION_CODES.O) {
  //          CreateShortcut(context, R.string.short_cut_name, R.drawable.icon, "myshortcutaction");
//        } else {
//            CreateShortcutLegacy(context, R.string.short_cut_name, R.drawable.icon, "myshortcutaction");
//        }

//        setShortCutTag(context);
//    }

    public static void CreateShortcutLegacy(Context context, int shortCutNameResId, int shortCutIconResId, String shortCutAction)
    {
        Intent intent = new Intent();
        intent.setAction("com.android.launcher.action.INSTALL_SHORTCUT");

        intent.putExtra(Intent.EXTRA_SHORTCUT_NAME, context.getString(shortCutNameResId));

        Log.e(AndroidPluginUtil.class.toString()+", name", context.getString(shortCutNameResId));

        intent.putExtra("duplicate", false);
        intent.putExtra(Intent.EXTRA_SHORTCUT_ICON, BitmapFactory.decodeResource(context.getResources(), shortCutIconResId));

        Log.e(AndroidPluginUtil.class.toString()+", icon id", ""+shortCutIconResId);

        Intent i = new Intent();
        String packageName = context.getPackageName();
        String actionName = packageName + ".shortcut." + shortCutAction;
        i.setAction(actionName);

        Log.e(AndroidPluginUtil.class.toString()+", action name", actionName);

        i.addCategory("android.intent.category.DEFAULT");
        ComponentName component = new ComponentName(context, com.unity3d.player.UnityPlayerActivity.class);
        i.setComponent(component);
        intent.putExtra(Intent.EXTRA_SHORTCUT_INTENT, i);
        context.sendBroadcast(intent);

        Log.e(AndroidPluginUtil.class.toString(), "broadcast complete");
        
    }

    public static void CreateShortcut(Context context, int shortCutNameResId, int shortCutIconResId, String shortCutAction) {
        ShortcutManager shortcutManager = (ShortcutManager) context.getSystemService(Context.SHORTCUT_SERVICE);
        String packageName = context.getPackageName();
        String actionName = packageName + ".shortcut." + shortCutAction;
        if (shortcutManager.isRequestPinShortcutSupported()) {
            Intent shortcutInfoIntent = new Intent(context, com.unity3d.player.UnityPlayerActivity.class);
            shortcutInfoIntent.setAction(actionName); //action必须设置，不然报错
            ShortcutInfo info = new ShortcutInfo.Builder(context, actionName)
                    .setIcon(Icon.createWithResource(context, shortCutIconResId))
                    .setShortLabel(context.getString(shortCutNameResId))
                    .setIntent(shortcutInfoIntent)
                    .build();
            //当添加快捷方式的确认弹框弹出来时，将被回调,这块回调是8.0新加的后续响应，现在没写新的业务
            PendingIntent shortcutCallbackIntent = PendingIntent.getBroadcast(context, 0, new Intent(), PendingIntent.FLAG_UPDATE_CURRENT);
            shortcutManager.requestPinShortcut(info, shortcutCallbackIntent.getIntentSender());
        }
    }

    public static boolean getShortCutTag(Context context) {
        SharedPreferences sp = context.getSharedPreferences(FILE_SHORTCUT, Context.MODE_PRIVATE);
        return sp.getBoolean(KEY_SHORTCUT, false);
    }

    public static void setShortCutTag(Context context) {
        SharedPreferences sp = context.getSharedPreferences(FILE_SHORTCUT, Context.MODE_PRIVATE);
        SharedPreferences.Editor editor = sp.edit();
        editor.putBoolean(KEY_SHORTCUT, true);
        editor.apply();
    }

    public static void setVibrator()
    {
        Context context = UnityPlayer.currentActivity.getApplicationContext();
        if (context == null) {
            return;
        }

        Vibrator vibrator = (Vibrator) context.getSystemService(VIBRATOR_SERVICE);
        if (!vibrator.hasVibrator()) {
            return;
        }

        if (Build.VERSION.SDK_INT >= Build.VERSION_CODES.O) {
            VibrationEffect vibrationEffect = VibrationEffect.createOneShot(20, 80);
            vibrator.vibrate(vibrationEffect);
        } else {
            vibrator.vibrate(20); //调用android系统的震动接口，自定义时间为30毫秒
        }
    }
}
