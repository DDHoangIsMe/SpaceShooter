using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(RectTransform))]
public class SafeAreaUI : MonoBehaviour
{
    private RectTransform panel;
    private Rect lastSafeArea = new Rect(0, 0, 0, 0);
    private ScreenOrientation lastOrientation = ScreenOrientation.AutoRotation;

    void Awake()
    {
        panel = GetComponent<RectTransform>();
        ApplySafeArea();
    }

    // void Update()
    // {
    //     if (Application.isMobilePlatform && (Screen.safeArea != lastSafeArea || Screen.orientation != lastOrientation))
    //     {
    //         ApplySafeArea();
    //     }
    // }

    void ApplySafeArea()
    {
        Rect safeArea = Screen.safeArea;

        // lastSafeArea = safeArea;
        lastOrientation = Screen.orientation;

        // Convert safe area rectangle from absolute pixels to normalized anchor coordinates
        Vector2 anchorMin = safeArea.position;
        Vector2 anchorMax = safeArea.position + safeArea.size;
Debug.Log($"anchor{anchorMin} {anchorMax} {safeArea.size}");
        anchorMin.x /= Screen.width;
        anchorMin.y /= Screen.height;
        anchorMax.x /= Screen.width;
        anchorMax.y /= Screen.height;

        panel.anchorMin = anchorMin;
        panel.anchorMax = anchorMax;

        Debug.Log($"anchor{anchorMin} {anchorMax} {safeArea.size}, \n minx {anchorMin.x} {Screen.width},\n miny {anchorMin.y} {Screen.height},\n max  {anchorMax.x} {anchorMax.y}");
        // Debug.Log($"[SafeAreaUI] Applied safe area: {safeArea}");
    }
}