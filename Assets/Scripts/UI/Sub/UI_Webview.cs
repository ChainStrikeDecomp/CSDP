#if UNITY_STANDALONE_LINUX
[CanBack]
public class UI_Webview : BaseSubUI
{
}
#else
using Gree.UnityWebView;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CanBack]
public class UI_Webview : BaseSubUI
{
    private Dictionary<string, Action<Dictionary<string, object>>> eventList = new();

    private UILabel title;
    private GameObject content;
    private WebViewObject webview;

    public override void Awake()
    {
        base.Awake();

        title = transform.Find("Base/Title/Label").GetComponent<UILabel>();
        content = transform.Find("Base/Box").gameObject;
        webview = content.AddComponent<WebViewObject>();

        EventDelegate.Set(transform.Find("Btn_x").GetComponent<UIButton>().onClick, CustomBackFunction);
    }

    public void SetCallback(string eventName, Action<Dictionary<string, object>> callback)
    {
        eventList[eventName] = callback;
    }

    public void StartView(string domain)
    {
        StartCoroutine(InnerStartView(domain));
    }

    public IEnumerator InnerStartView(string domain)
    {
        webview.Init(
            cb: (msg) =>
            {
                Debug.Log(string.Format("Javascript Call: ", msg));
            },
            ld: LoadWebview
        );

        while (!webview.IsInitialized())
        {
            yield return null;
        }

#if UNITY_EDITOR_OSX || UNITY_STANDALONE_OSX
        webViewObject.bitmapRefreshCycle = 1;
        webViewObject.devicePixelRatio = 1;  // 1 or 2
#endif
        var worldCorners = content.GetComponent<UISprite>().worldCorners;
        var guiCamera = UICamera.currentCamera;
        Vector3[] screenCorners = new Vector3[4];
        for (int i = 0; i < 4; i++)
        {
            screenCorners[i] = guiCamera.WorldToScreenPoint(worldCorners[i]);
        }

        var bottomPoint = (int) screenCorners[0].y;
        var leftPoint = (int)screenCorners[0].x;
        var topPoint = (int)screenCorners[1].y;
        var rightPoint = (int)screenCorners[2].x;

        webview.SetMargins(leftPoint, Screen.height - topPoint, Screen.width - rightPoint, bottomPoint);
        webview.SetVisibility(true);
        webview.LoadURL(domain);
    }

    private void LoadWebview(string msg)
    {
        Debug.Log(string.Format("Webview Loaded: ", msg));
#if UNITY_EDITOR_OSX || UNITY_STANDALONE_OSX || UNITY_IOS
        // NOTE: the following js definition is required only for UIWebView; if
        // enabledWKWebView is true and runtime has WKWebView, Unity.call is defined
        // directly by the native plugin.
        var js = @"
            if (!(window.webkit && window.webkit.messageHandlers)) {
                window.Unity = {
                    call: function(msg) {
                        window.location = 'unity:' + msg;
                    }
                };
            }
        ";
#elif UNITY_WEBPLAYER || UNITY_WEBGL
        var js = @"
            window.Unity = {
                call:function(msg) {
                    parent.unityWebView.sendMessage('WebViewObject', msg);
                }
            };
        ";
#else
        var js = "";
#endif
        webview.EvaluateJS(js + @"Unity.call('ua=' + navigator.userAgent)");
    }

    public override void CustomBackFunction()
    {
        StopAllCoroutines();
        Destroy(webview);
        UIManager.Instance.DeleteSubUI(UIManager.eSUB_UI.UI_Webview);
        if (eventList.TryGetValue("close", out var callback))
        {
            callback.Invoke(new());
        }
    }
}
#endif