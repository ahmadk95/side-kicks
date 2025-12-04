// WebViewOnPlaneAuto.cs
// Drop-in script that positions gree/unity-webview native overlay to follow a 3D plane.
// NOTE: native WebView is always on top of Unity UI/3D objects (no occlusion).
using System.Collections;
using UnityEngine;
using UnityEngine.Networking;

[DisallowMultipleComponent]
public class WebViewOnPlaneAuto : MonoBehaviour
{
    [Header("WebView")]
    [Tooltip("URL to open (http(s) or streaming assets path)")]
    public string url = "https://example.com";

    [Tooltip("If true the webview loads on Start")]
    public bool autoLoadOnStart = true;

    [Header("Target Plane")]
    [Tooltip("MeshRenderer of the 3D plane (or any mesh) the webview should align with")]
    public MeshRenderer targetPlane;

    [Tooltip("If true, hide the plane renderer after the webview finishes loading")]
    public bool hidePlaneWhenLoaded = true;

    [Tooltip("If true, only show the webview when the plane faces the camera")]
    public bool onlyWhenFacingCamera = true;

    [Tooltip("Use Camera.main if null; set this if you use a different camera")]
    public Camera referenceCamera;

    [Header("Update")]
    [Tooltip("If > 0, update margins at this interval (seconds). Use 0 to update every frame.")]
    public float updateInterval = 0f;

    [Tooltip("Smooth margins changes (lerp). 0 = instant.")]
    [Range(0f, 1f)]
    public float smoothing = 0.15f;

    [Header("Safe area")]
    [Tooltip("If true, adjust top/bottom for Screen.safeArea (notch devices)")]
    public bool accountForSafeArea = true;

    // Internal
    WebViewObject webViewObject;
    bool webViewLoaded = false;
    int currentLeft = -1, currentTop = -1, currentRight = -1, currentBottom = -1;
    Vector4 smoothTarget = Vector4.zero; // left, top, right, bottom (float for smoothing)

    void Start()
    {
        if (referenceCamera == null) referenceCamera = Camera.main;
        StartCoroutine(InitAndMaybeLoad());
    }

    IEnumerator InitAndMaybeLoad()
    {
        // create webview object
        webViewObject = (new GameObject("WebViewObject")).AddComponent<WebViewObject>();

#if UNITY_EDITOR_OSX || UNITY_STANDALONE_OSX
        webViewObject.canvas = GameObject.Find("Canvas");
#endif

        webViewObject.Init(
            cb: (msg) => { Debug.Log("[WebViewOnPlaneAuto] JS msg: " + msg); },
            err: (msg) => { Debug.LogError("[WebViewOnPlaneAuto] Error: " + msg); },
            httpErr: (msg) => { Debug.LogError("[WebViewOnPlaneAuto] HTTP Error: " + msg); },
            started: (msg) => { Debug.Log("[WebViewOnPlaneAuto] Started: " + msg); },
            ld: (msg) =>
            {
                Debug.Log("[WebViewOnPlaneAuto] Loaded: " + msg);
                webViewLoaded = true;
                if (hidePlaneWhenLoaded && targetPlane != null)
                    targetPlane.enabled = false;
            }
        );

        // wait until plugin initialized
        while (!webViewObject.IsInitialized())
            yield return null;

        webViewObject.SetVisibility(true);
        webViewObject.SetTextZoom(100);

        // initial margins application (so webview won't appear full-screen briefly)
        ApplyMarginsImmediateOrDefault();

        if (autoLoadOnStart)
        {
#if !UNITY_WEBPLAYER && !UNITY_WEBGL
            if (url.StartsWith("http"))
            {
                webViewObject.LoadURL(url.Replace(" ", "%20"));
            }
            else
            {
                // if local streaming asset path
                var path = System.IO.Path.Combine(Application.streamingAssetsPath, url);
                if (path.Contains("://"))
                {
#if UNITY_2018_4_OR_NEWER
                    var uwr = UnityWebRequest.Get(path);
                    yield return uwr.SendWebRequest();
                    var bytes = uwr.downloadHandler.data;
                    var dst = System.IO.Path.Combine(Application.temporaryCachePath, url);
                    System.IO.File.WriteAllBytes(dst, bytes);
                    webViewObject.LoadURL("file://" + dst.Replace(" ", "%20"));
#else
                    var www = new WWW(path);
                    yield return www;
                    var dst = System.IO.Path.Combine(Application.temporaryCachePath, url);
                    System.IO.File.WriteAllBytes(dst, www.bytes);
                    webViewObject.LoadURL("file://" + dst.Replace(" ", "%20"));
#endif
                }
                else
                {
                    webViewObject.LoadURL("file://" + path.Replace(" ", "%20"));
                }
            }
#else
            webViewObject.LoadURL(url.Replace(" ", "%20"));
#endif
        }

        // Start update loop: every frame or interval
        if (updateInterval <= 0f)
        {
            // per-frame
            StartCoroutine(UpdateMarginsEveryFrame());
        }
        else
        {
            StartCoroutine(UpdateMarginsEveryInterval(updateInterval));
        }
    }

    IEnumerator UpdateMarginsEveryFrame()
    {
        while (webViewObject != null)
        {
            UpdateMargins();
            yield return null;
        }
    }

    IEnumerator UpdateMarginsEveryInterval(float interval)
    {
        while (webViewObject != null)
        {
            UpdateMargins();
            yield return new WaitForSeconds(interval);
        }
    }

    void ApplyMarginsImmediateOrDefault()
    {
        if (targetPlane != null)
            ApplyMarginsForPlaneImmediate();
        else
            webViewObject.SetMargins(0, 0, 0, 0);
    }

    void UpdateMargins()
    {
        if (webViewObject == null) return;

        if (targetPlane == null)
            return;

        // check facing
        if (onlyWhenFacingCamera && referenceCamera != null)
        {
            Vector3 toCamera = referenceCamera.transform.position - targetPlane.transform.position;
            bool facing = Vector3.Dot(targetPlane.transform.forward, toCamera) < 0f; // plane.forward points out of front face; adjust if your plane's normal differs
            if (!facing)
            {
                // hide webview if plane facing away
                webViewObject.SetVisibility(false);
                return;
            }
            else
            {
                webViewObject.SetVisibility(true);
            }
        }

        Camera cam = referenceCamera != null ? referenceCamera : Camera.main;
        if (cam == null) return;

        // compute screen-space bounds from renderer bounds by projecting 8 AABB corners
        Bounds b = targetPlane.bounds;
        Vector3 c = b.center;
        Vector3 e = b.extents;
        Vector3[] corners = new Vector3[8];
        int idx = 0;
        for (int x = -1; x <= 1; x += 2)
            for (int y = -1; y <= 1; y += 2)
                for (int z = -1; z <= 1; z += 2)
                    corners[idx++] = c + Vector3.Scale(e, new Vector3(x, y, z));

        Vector2 min = new Vector2(float.MaxValue, float.MaxValue);
        Vector2 max = new Vector2(float.MinValue, float.MinValue);
        bool anyInFront = false;

        foreach (var w in corners)
        {
            Vector3 sp = cam.WorldToScreenPoint(w);
            if (sp.z > 0) anyInFront = true;
            min.x = Mathf.Min(min.x, sp.x);
            min.y = Mathf.Min(min.y, sp.y);
            max.x = Mathf.Max(max.x, sp.x);
            max.y = Mathf.Max(max.y, sp.y);
        }

        // clamp to screen
        min.x = Mathf.Clamp(min.x, 0f, Screen.width);
        min.y = Mathf.Clamp(min.y, 0f, Screen.height);
        max.x = Mathf.Clamp(max.x, 0f, Screen.width);
        max.y = Mathf.Clamp(max.y, 0f, Screen.height);

        // pixel coords
        int leftPx = Mathf.RoundToInt(min.x);
        int rightPx = Mathf.RoundToInt(max.x);
        int bottomPx = Mathf.RoundToInt(min.y);
        int topPx = Mathf.RoundToInt(max.y);

        // convert to SetMargins expected values
        int left = leftPx;
        int right = Mathf.RoundToInt(Screen.width - rightPx);
        int bottom = bottomPx;
        int top = Mathf.RoundToInt(Screen.height - topPx);

        // safe area adjustments
        if (accountForSafeArea)
        {
            Rect safe = Screen.safeArea;
            int safeTopInset = Mathf.RoundToInt(Screen.height - safe.yMax);
            int safeBottomInset = Mathf.RoundToInt(safe.y);
            top = Mathf.Clamp(top + safeTopInset, 0, Screen.height);
            bottom = Mathf.Clamp(bottom - safeBottomInset, 0, Screen.height);
        }

        // clamp final
        left = Mathf.Clamp(left, 0, Screen.width);
        right = Mathf.Clamp(right, 0, Screen.width);
        top = Mathf.Clamp(top, 0, Screen.height);
        bottom = Mathf.Clamp(bottom, 0, Screen.height);

        // If very small area (e.g. < 10 px width/height) avoid showing and hide webview
        int widthPx = Screen.width - left - right;
        int heightPx = Screen.height - top - bottom;
        if (widthPx < 10 || heightPx < 10 || !anyInFront)
        {
            webViewObject.SetVisibility(false);
            return;
        }
        else
        {
            webViewObject.SetVisibility(true);
        }

        // smoothing: lerp smoothTarget toward new vec
        Vector4 target = new Vector4(left, top, right, bottom);
        if (smoothTarget == Vector4.zero || smoothing <= 0f)
        {
            // instant
            smoothTarget = target;
        }
        else
        {
            smoothTarget = Vector4.Lerp(smoothTarget, target, 1f - smoothing);
        }

        // Round to ints for the SetMargins call
        int sleft = Mathf.RoundToInt(smoothTarget.x);
        int stop = Mathf.RoundToInt(smoothTarget.y);
        int sright = Mathf.RoundToInt(smoothTarget.z);
        int sbottom = Mathf.RoundToInt(smoothTarget.w);

        // Avoid redundant native calls
        if (sleft != currentLeft || stop != currentTop || sright != currentRight || sbottom != currentBottom)
        {
            currentLeft = sleft; currentTop = stop; currentRight = sright; currentBottom = sbottom;
            webViewObject.SetMargins(currentLeft, currentTop, currentRight, currentBottom);
            // optional debug
            // Debug.Log($"[WebViewOnPlaneAuto] SetMargins L{currentLeft} T{currentTop} R{currentRight} B{currentBottom} (w:{widthPx} h:{heightPx})");
        }
    }

    void ApplyMarginsForPlaneImmediate()
    {
        if (targetPlane == null || webViewObject == null) return;

        Camera cam = referenceCamera != null ? referenceCamera : Camera.main;
        if (cam == null) return;

        Bounds b = targetPlane.bounds;
        Vector3 c = b.center;
        Vector3 e = b.extents;
        Vector3[] corners = new Vector3[8];
        int idx = 0;
        for (int x = -1; x <= 1; x += 2)
            for (int y = -1; y <= 1; y += 2)
                for (int z = -1; z <= 1; z += 2)
                    corners[idx++] = c + Vector3.Scale(e, new Vector3(x, y, z));

        Vector2 min = new Vector2(float.MaxValue, float.MaxValue);
        Vector2 max = new Vector2(float.MinValue, float.MinValue);
        bool anyInFront = false;

        foreach (var w in corners)
        {
            Vector3 sp = cam.WorldToScreenPoint(w);
            if (sp.z > 0) anyInFront = true;
            min.x = Mathf.Min(min.x, sp.x);
            min.y = Mathf.Min(min.y, sp.y);
            max.x = Mathf.Max(max.x, sp.x);
            max.y = Mathf.Max(max.y, sp.y);
        }

        min.x = Mathf.Clamp(min.x, 0f, Screen.width);
        min.y = Mathf.Clamp(min.y, 0f, Screen.height);
        max.x = Mathf.Clamp(max.x, 0f, Screen.width);
        max.y = Mathf.Clamp(max.y, 0f, Screen.height);

        int leftPx = Mathf.RoundToInt(min.x);
        int rightPx = Mathf.RoundToInt(max.x);
        int bottomPx = Mathf.RoundToInt(min.y);
        int topPx = Mathf.RoundToInt(max.y);

        int left = leftPx;
        int right = Mathf.RoundToInt(Screen.width - rightPx);
        int bottom = bottomPx;
        int top = Mathf.RoundToInt(Screen.height - topPx);

        if (accountForSafeArea)
        {
            Rect safe = Screen.safeArea;
            int safeTopInset = Mathf.RoundToInt(Screen.height - safe.yMax);
            int safeBottomInset = Mathf.RoundToInt(safe.y);
            top = Mathf.Clamp(top + safeTopInset, 0, Screen.height);
            bottom = Mathf.Clamp(bottom - safeBottomInset, 0, Screen.height);
        }

        left = Mathf.Clamp(left, 0, Screen.width);
        right = Mathf.Clamp(right, 0, Screen.width);
        top = Mathf.Clamp(top, 0, Screen.height);
        bottom = Mathf.Clamp(bottom, 0, Screen.height);

        webViewObject.SetMargins(left, top, right, bottom);
        currentLeft = left; currentTop = top; currentRight = right; currentBottom = bottom;
        smoothTarget = new Vector4(left, top, right, bottom);
    }

    void OnDestroy()
    {
        if (webViewObject != null)
        {
            webViewObject.SetVisibility(false);
            Destroy(webViewObject.gameObject);
            webViewObject = null;
        }
    }
}
