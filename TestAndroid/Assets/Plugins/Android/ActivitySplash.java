package com.kkk.android;

import android.app.Activity;
import android.content.Intent;
import android.os.Bundle;

import com.unity3d.player.UnityPlayer;

public class ActivitySplash extends Activity {

    @Override
    protected void onCreate(Bundle savedInstanceState) {
        super.onCreate(savedInstanceState);

//        if (UnityPlayer.currentActivity == null) {
//            Intent intent = new Intent();
//            intent.setClassName(getApplicationContext(), getApplicationContext().getPackageName() +  ".UnityPlayerActivity");
//            startActivity(intent);
//        }
        startActivity(new Intent(ActivitySplash.this, ActivityUnity.class));

        finish();
    }
}
