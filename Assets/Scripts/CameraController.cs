using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Canvas))]
public class CameraController : MonoBehaviour
{
    public Camera mainCamera;

    void Start()
    {
        if (!mainCamera)
            mainCamera = Camera.main;

        SetupCamera();
        SetupCanvas();
        AdjustForMobile();
    }

    // ❌ دیگر Camera.rect نداریم
    void SetupCamera()
    {
        // فقط اطمینان از Ortho یا Perspective
        mainCamera.rect = new Rect(0, 0, 1, 1);
    }

    void SetupCanvas()
    {
        Canvas canvas = GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay; // 🔥 مهم
        canvas.worldCamera = null;

        CanvasScaler scaler = GetComponent<CanvasScaler>();
        if (!scaler)
            scaler = gameObject.AddComponent<CanvasScaler>();

        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = 0.5f;
    }

    void AdjustForMobile()
    {
        #if UNITY_ANDROID || UNITY_IOS
        Button[] buttons = FindObjectsOfType<Button>();
        foreach (Button btn in buttons)
        {
            RectTransform rt = btn.GetComponent<RectTransform>();
            rt.sizeDelta = new Vector2(
                Mathf.Max(rt.sizeDelta.x, 100),
                Mathf.Max(rt.sizeDelta.y, 100)
            );
        }
        #endif
    }
}