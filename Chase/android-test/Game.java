package ir.flyingslipper.chase.pursuit;

import android.app.Activity;
import android.content.res.AssetManager;
import android.os.Bundle;
import android.view.View;
import android.view.WindowManager;
import android.webkit.*;
import java.io.IOException;

public final class Game extends Activity {
    private WebView game;
    private static final String PAGE = "https://appassets.androidplatform.net/game.html";

    @Override public void onCreate(Bundle state) {
        super.onCreate(state);
        getWindow().addFlags(WindowManager.LayoutParams.FLAG_KEEP_SCREEN_ON);
        game = new WebView(this);
        game.setBackgroundColor(0xff0e4053);
        setContentView(game);
        WebSettings settings = game.getSettings();
        settings.setAllowFileAccess(false);
        settings.setAllowContentAccess(false);
        settings.setJavaScriptEnabled(true);
        settings.setDomStorageEnabled(true);
        settings.setCacheMode(WebSettings.LOAD_NO_CACHE);
        game.setWebViewClient(new WebViewClient() {
            @Override public boolean shouldOverrideUrlLoading(WebView w, WebResourceRequest r) {
                return true;
            }
            @Override public WebResourceResponse shouldInterceptRequest(WebView w, WebResourceRequest r) {
                if (PAGE.equals(r.getUrl().toString())) {
                    try {
                        return new WebResourceResponse("text/html", "UTF-8",
                                getAssets().open("game.html", AssetManager.ACCESS_STREAMING));
                    } catch (IOException e) {
                        runOnUiThread(() -> showError());
                    }
                }
                return super.shouldInterceptRequest(w, r);
            }
        });
        game.addJavascriptInterface(new TouchFeedback(), "Playtest");
        game.loadUrl(PAGE);
    }

    public final class TouchFeedback {
        @JavascriptInterface public void pulse() {
            runOnUiThread(() -> {
                if (game != null && game.hasWindowFocus()) {
                    game.performHapticFeedback(android.view.HapticFeedbackConstants.KEYBOARD_TAP);
                }
            });
        }
    }

    private void showError() {
        android.widget.Toast.makeText(this, "خطا در اجرای بازی", android.widget.Toast.LENGTH_LONG).show();
    }

    @Override public void onWindowFocusChanged(boolean focus) {
        super.onWindowFocusChanged(focus);
        if (focus) getWindow().getDecorView().setSystemUiVisibility(
                View.SYSTEM_UI_FLAG_HIDE_NAVIGATION | View.SYSTEM_UI_FLAG_FULLSCREEN
                | View.SYSTEM_UI_FLAG_IMMERSIVE_STICKY);
    }
    @Override protected void onPause() {
        if (game != null) {
            game.evaluateJavascript("window.pauseChase?.()", null);
            game.onPause();
        }
        super.onPause();
    }
    @Override protected void onResume() {
        super.onResume();
        if (game != null) game.onResume();
    }
    @Override public void onBackPressed() {
        game.evaluateJavascript("window.pauseChase?.()", value -> {
            if (!"true".equals(value)) finish();
        });
    }
    @Override protected void onDestroy() {
        if (game != null) {
            game.destroy();
            game = null;
        }
        super.onDestroy();
    }
}
