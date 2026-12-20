
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using VIVE.OpenXR;
using VIVE.OpenXR.Hand;

[DefaultExecutionOrder(-90)]
public class HandUIController : MonoBehaviour
{
    public enum SelectionMode
    {
        Pinch,
        Dwell,
        PinchOrDwell
    }

    public bool isLeft = false;

    [Header("Scene References")]
    public Transform trackingOrigin;
    public Camera vrCamera;
    public Camera gameCamera;
    public Transform gameScreen;
    public GraphicRaycaster uiRaycaster;

    [Header("Selection Mode")]
    public SelectionMode selectionMode = SelectionMode.Pinch;

    [Header("Pinch Settings")]
    public float pinchDistance = 0.035f;
    public float releaseDistance = 0.055f;
    public float targetGraceTime = 0.15f;
    public float pinchConfirmTime = 0.05f;
    public float pinchLockDistance = 0.045f;

    [Header("Dwell Settings")]
    public float dwellTime = 1.5f;

    [Header("Click Protection")]
    public float clickCooldown = 0.5f;

    [Header("Pointer Stability")]
    public float pointerSmoothing = 18f;
    public float rayOriginSmoothing = 25f;
    public float directionSmoothing = 25f;
    public float aimDeadzone = 0.008f;
    public float fastSmoothing = 40f;

    [Header("Tracking Stability")]
    public float trackingGraceTime = 0.15f;

    [Header("Pointer Appearance")]
    public float pointerSize = 25f;

    public Color pointerColor =
        new Color(0f, 0.75f, 1f, 1f);

    public Color progressColor =
        new Color(0f, 1f, 0.53f, 1f);

    [Header("Visible Tracking Ray")]
    public bool showTrackingRay = true;
    public float rayWidth = 0.004f;
    public float rayLength = 2.5f;
    public Material trackingRayMaterial;

    [Header("Optional UI Panel")]
    public GameObject interactionPanel;

    private static float lastClickTime = -100f;

    private LineRenderer trackingRay;
    private Material runtimeRayMaterial;

    private bool poseInitialized;
    private bool pointerInitialized;

    private bool pinchReady;
    private bool pinchLocked;
    private bool pinchConsumed;
    private bool dwellConsumed;

    private float pinchTimer;
    private float dwellTimer;

    private float lastTargetTime = -100f;
    private float lastValidTrackingTime = -100f;

    private Vector3 smoothedOrigin;
    private Vector3 smoothedDirection;

    private Vector2 smoothedUV;
    private Vector2 lockedUV;
    private Vector2 lastTargetUV;

    private GameObject hoveredObject;
    private GameObject lastValidTarget;
    private GameObject lockedTarget;

    private RectTransform canvasRect;
    private RectTransform cursorRect;

    private Image cursorImage;
    private Image progressImage;

    private Texture2D pointerTexture;
    private Sprite pointerSprite;

    private readonly List<RaycastResult> results =
        new List<RaycastResult>();

    [RuntimeInitializeOnLoadMethod(
        RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetSharedState()
    {
        lastClickTime = -100f;
    }

    private void Start()
    {
        CreatePointer();
        CreateTrackingRay();
    }

    // =========================================
    // CREATE VISIBLE TRACKING RAY
    // =========================================

    private void CreateTrackingRay()
    {
        GameObject obj =
            new GameObject("HandTrackingRay");

        obj.transform.SetParent(transform, false);

        if (gameScreen != null)
        {
            obj.layer = gameScreen.gameObject.layer;
        }

        trackingRay = obj.AddComponent<LineRenderer>();

        trackingRay.useWorldSpace = true;
        trackingRay.positionCount = 2;

        trackingRay.startWidth = rayWidth;
        trackingRay.endWidth = rayWidth;

        trackingRay.numCapVertices = 4;

        trackingRay.shadowCastingMode =
            UnityEngine.Rendering.ShadowCastingMode.Off;

        trackingRay.receiveShadows = false;

        if (trackingRayMaterial != null)
        {
            trackingRay.sharedMaterial =
                trackingRayMaterial;
        }
        else
        {
            Shader shader = Shader.Find(
                "Universal Render Pipeline/Particles/Unlit");

            if (shader == null)
            {
                shader = Shader.Find("Sprites/Default");
            }

            if (shader != null)
            {
                runtimeRayMaterial =
                    new Material(shader);

                trackingRay.sharedMaterial =
                    runtimeRayMaterial;
            }
        }

        trackingRay.enabled = false;
    }

    // =========================================
    // CREATE UI POINTER
    // =========================================

    private void CreatePointer()
    {
        if (uiRaycaster == null)
            return;

        canvasRect =
            uiRaycaster.GetComponent<RectTransform>();

        if (canvasRect == null)
            return;

        GameObject cursor = new GameObject(
            isLeft ? "LeftHandPointer" : "RightHandPointer",
            typeof(RectTransform),
            typeof(CanvasRenderer),
            typeof(Image));

        cursor.transform.SetParent(canvasRect, false);

        cursorRect =
            cursor.GetComponent<RectTransform>();

        cursorRect.anchorMin =
            new Vector2(0.5f, 0.5f);

        cursorRect.anchorMax =
            new Vector2(0.5f, 0.5f);

        cursorRect.pivot =
            new Vector2(0.5f, 0.5f);

        cursorRect.sizeDelta =
            new Vector2(pointerSize, pointerSize);

        int size = 64;

        pointerTexture = new Texture2D(
            size,
            size,
            TextureFormat.RGBA32,
            false);

        pointerTexture.wrapMode =
            TextureWrapMode.Clamp;

        Vector2 center =
            new Vector2(size / 2f, size / 2f);

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float distance = Vector2.Distance(
                    new Vector2(x, y),
                    center);

                float alpha = Mathf.Clamp01(
                    size / 2f - distance);

                pointerTexture.SetPixel(
                    x,
                    y,
                    new Color(1f, 1f, 1f, alpha));
            }
        }

        pointerTexture.Apply();

        pointerSprite = Sprite.Create(
            pointerTexture,
            new Rect(0, 0, size, size),
            new Vector2(0.5f, 0.5f));

        cursorImage = cursor.GetComponent<Image>();

        cursorImage.sprite = pointerSprite;
        cursorImage.color = pointerColor;
        cursorImage.raycastTarget = false;

        GameObject progress = new GameObject(
            "SelectionProgress",
            typeof(RectTransform),
            typeof(CanvasRenderer),
            typeof(Image));

        progress.transform.SetParent(cursorRect, false);

        RectTransform progressRect =
            progress.GetComponent<RectTransform>();

        progressRect.anchorMin = Vector2.zero;
        progressRect.anchorMax = Vector2.one;

        progressRect.offsetMin = Vector2.zero;
        progressRect.offsetMax = Vector2.zero;

        progressImage =
            progress.GetComponent<Image>();

        progressImage.sprite = pointerSprite;
        progressImage.color = progressColor;
        progressImage.raycastTarget = false;

        progressImage.type = Image.Type.Filled;

        progressImage.fillMethod =
            Image.FillMethod.Radial360;

        progressImage.fillOrigin =
            (int)Image.Origin360.Top;

        progressImage.fillAmount = 0f;

        cursor.SetActive(false);
    }

    // =========================================
    // HAND JOINT UTILITIES
    // =========================================

    private Vector3 GetPosition(
        XrHandJointLocationEXT joint)
    {
        return new Vector3(
            joint.pose.position.x,
            joint.pose.position.y,
            -joint.pose.position.z);
    }

    private bool IsJointTracked(
        XrHandJointLocationEXT joint)
    {
        return ((UInt64)joint.locationFlags &
            (UInt64)XrSpaceLocationFlags
            .XR_SPACE_LOCATION_POSITION_TRACKED_BIT) != 0;
    }

    private float SmoothFactor(float speed)
    {
        return 1f - Mathf.Exp(
            -Mathf.Max(speed, 0.01f) *
            Time.unscaledDeltaTime);
    }

    // =========================================
    // MAIN HAND TRACKING UPDATE
    // =========================================

    private void LateUpdate()
    {
        // Completely disable UI interaction
        // during active fruit slicing.

        if (interactionPanel != null &&
            !interactionPanel.activeInHierarchy)
        {
            ResetTracking(true);
            return;
        }

        if (trackingOrigin == null ||
            vrCamera == null ||
            gameCamera == null ||
            gameScreen == null ||
            uiRaycaster == null ||
            EventSystem.current == null)
        {
            ResetTracking(true);
            return;
        }

        if (!XR_EXT_hand_tracking.Interop.GetJointLocations(
            isLeft,
            out XrHandJointLocationEXT[] joints)
            || joints == null ||
            joints.Length <= 10)
        {
            ResetTracking();
            return;
        }

        // OpenXR hand joint indices:
        // 0  = Palm
        // 5  = Thumb tip
        // 7  = Index proximal
        // 9  = Index distal
        // 10 = Index tip

        if (!IsJointTracked(joints[7]) ||
            !IsJointTracked(joints[9]) ||
            !IsJointTracked(joints[10]))
        {
            ResetTracking();
            return;
        }

        Vector3 indexBase =
            trackingOrigin.TransformPoint(
                GetPosition(joints[7]));

        Vector3 indexDistal =
            trackingOrigin.TransformPoint(
                GetPosition(joints[9]));

        Vector3 indexTip =
            trackingOrigin.TransformPoint(
                GetPosition(joints[10]));

        // =====================================
        // PALM-ASSISTED AIMING
        // =====================================

        Vector3 fingerDirection =
            indexDistal - indexBase;

        if (fingerDirection.sqrMagnitude < 0.000001f)
        {
            ResetTracking();
            return;
        }

        fingerDirection.Normalize();

        if (IsJointTracked(joints[0]))
        {
            Vector3 palmWorld =
                trackingOrigin.TransformPoint(
                    GetPosition(joints[0]));

            Vector3 palmDirection =
                indexTip - palmWorld;

            if (palmDirection.sqrMagnitude > 0.000001f)
            {
                palmDirection.Normalize();

                fingerDirection = Vector3.Lerp(
                    fingerDirection,
                    palmDirection,
                    0.65f).normalized;
            }
        }

        // =====================================
        // PINCH DETECTION
        // =====================================

        bool thumbTracked =
            IsJointTracked(joints[5]);

        float pinchGap = float.PositiveInfinity;

        if (thumbTracked)
        {
            pinchGap = Vector3.Distance(
                GetPosition(joints[5]),
                GetPosition(joints[10]));
        }

        lastValidTrackingTime =
            Time.unscaledTime;

        // =====================================
        // SMOOTH RAY ORIGIN AND DIRECTION
        // =====================================

        if (!poseInitialized)
        {
            smoothedOrigin = indexTip;

            smoothedDirection =
                fingerDirection;

            poseInitialized = true;
        }
        else
        {
            float originMovement =
                Vector3.Distance(
                    smoothedOrigin,
                    indexTip);

            // Suppress tiny fingertip movements.

            if (originMovement > 0.002f)
            {
                smoothedOrigin = Vector3.Lerp(
                    smoothedOrigin,
                    indexTip,
                    SmoothFactor(rayOriginSmoothing));
            }

            float directionAngle = Vector3.Angle(
                smoothedDirection,
                fingerDirection);

            float adaptiveDirectionSpeed =
                Mathf.Lerp(
                    directionSmoothing,
                    fastSmoothing,
                    Mathf.Clamp01(directionAngle / 15f));

            smoothedDirection = Vector3.Slerp(
                smoothedDirection,
                fingerDirection,
                SmoothFactor(adaptiveDirectionSpeed)
            ).normalized;
        }

        bool allowPinch =
            selectionMode != SelectionMode.Dwell;

        if (!thumbTracked)
        {
            ResetPinch();
        }
        else if (pinchGap >= Mathf.Max(
            releaseDistance,
            pinchDistance + 0.005f))
        {
            pinchReady = true;
            pinchLocked = false;
            pinchConsumed = false;

            pinchTimer = 0f;
            lockedTarget = null;
        }

        // =====================================
        // LOCK AIM BEFORE PINCHING
        // =====================================

        if (allowPinch &&
            thumbTracked &&
            pinchReady &&
            !pinchLocked &&
            !pinchConsumed &&
            pinchGap <= Mathf.Max(
                pinchLockDistance,
                pinchDistance))
        {
            GameObject candidate = hoveredObject;

            Vector2 candidateUV = smoothedUV;

            if (!IsValidButton(candidate) &&
                Time.unscaledTime - lastTargetTime
                <= targetGraceTime)
            {
                candidate = lastValidTarget;
                candidateUV = lastTargetUV;
            }

            if (IsValidButton(candidate))
            {
                pinchLocked = true;
                lockedTarget = candidate;
                lockedUV = candidateUV;
                pinchTimer = 0f;
            }
        }

        // =====================================
        // RAY TO GAME SCREEN
        // =====================================

        Plane screenPlane = new Plane(
            gameScreen.forward,
            gameScreen.position);

        Ray ray = new Ray(
            smoothedOrigin,
            smoothedDirection);

        Vector2 rawUV;

        if (pinchLocked)
        {
            rawUV = lockedUV;
        }
        else
        {
            if (!screenPlane.Raycast(
                ray, out float enter) ||
                enter > rayLength)
            {
                ClearAim();
                HideRay();
                return;
            }

            Vector3 hitPoint =
                ray.GetPoint(enter);

            Vector3 localPoint =
                gameScreen.InverseTransformPoint(
                    hitPoint);

            rawUV = new Vector2(
                localPoint.x + 0.5f,
                localPoint.y + 0.5f);

            // Hide ray outside the game screen.

            if (rawUV.x < 0f ||
                rawUV.x > 1f ||
                rawUV.y < 0f ||
                rawUV.y > 1f)
            {
                ClearAim();
                HideRay();
                return;
            }
        }

        // =====================================
        // ADAPTIVE POINTER SMOOTHING
        // =====================================

        if (!pointerInitialized || pinchLocked)
        {
            smoothedUV = rawUV;
            pointerInitialized = true;
        }
        else
        {
            float movement = Vector2.Distance(
                smoothedUV,
                rawUV);

            if (movement > aimDeadzone)
            {
                float adaptiveSpeed = Mathf.Lerp(
                    pointerSmoothing,
                    fastSmoothing,
                    Mathf.Clamp01(movement / 0.08f));

                smoothedUV = Vector2.Lerp(
                    smoothedUV,
                    rawUV,
                    SmoothFactor(adaptiveSpeed));
            }
        }

        Vector2 screenPosition = new Vector2(
            smoothedUV.x * gameCamera.pixelWidth,
            smoothedUV.y * gameCamera.pixelHeight);

        UpdatePointer(screenPosition);

        // =====================================
        // DETECT UI BUTTONS
        // =====================================

        PointerEventData pointer =
            new PointerEventData(EventSystem.current);

        pointer.position = screenPosition;

        pointer.button =
            PointerEventData.InputButton.Left;

        pointer.pointerId = isLeft ? -10 : -11;

        results.Clear();

        uiRaycaster.Raycast(pointer, results);

        GameObject target = null;

        if (results.Count > 0)
        {
            target = ExecuteEvents.GetEventHandler
                <IPointerClickHandler>(
                    results[0].gameObject);
        }

        if (!IsValidButton(target))
        {
            target = null;
        }

        // Cancel selection if the locked button
        // disappears or becomes unavailable.

        if (pinchLocked && target != lockedTarget)
        {
            ResetPinch();
        }

        if (target != null)
        {
            lastValidTarget = target;
            lastTargetTime = Time.unscaledTime;
            lastTargetUV = smoothedUV;
        }

        UpdateHover(target, pointer);

        Color color = target != null
            ? progressColor
            : pointerColor;

        if (cursorImage != null)
        {
            cursorImage.color = color;
        }

        // =====================================
        // DRAW SHORT SCREEN-BOUND RAY
        // =====================================

        Vector3 end = gameScreen.TransformPoint(
            new Vector3(
                smoothedUV.x - 0.5f,
                smoothedUV.y - 0.5f,
                0f));

        end += (vrCamera.transform.position - end)
            .normalized * 0.005f;

        if (Vector3.Distance(smoothedOrigin, end)
            <= rayLength)
        {
            DrawRay(end, color);
        }
        else
        {
            ClearAim();
            HideRay();
            return;
        }

        // =====================================
        // CONFIRM PINCH SELECTION
        // =====================================

        if (allowPinch)
        {
            if (pinchReady &&
                pinchLocked &&
                !pinchConsumed &&
                thumbTracked &&
                pinchGap <= pinchDistance &&
                target == lockedTarget &&
                IsValidButton(lockedTarget))
            {
                pinchTimer += Time.unscaledDeltaTime;

                if (progressImage != null)
                {
                    progressImage.fillAmount =
                        Mathf.Clamp01(
                            pinchTimer /
                            Mathf.Max(
                                pinchConfirmTime,
                                0.01f));
                }

                if (pinchTimer >= pinchConfirmTime)
                {
                    pinchConsumed = true;
                    pinchReady = false;
                    dwellConsumed = true;

                    TryClick(lockedTarget, pointer);

                    return;
                }
            }
            else
            {
                pinchTimer = 0f;

                if (progressImage != null)
                {
                    progressImage.fillAmount = 0f;
                }
            }
        }

        // =====================================
        // OPTIONAL DWELL SELECTION
        // =====================================

        if (selectionMode != SelectionMode.Pinch &&
            !pinchLocked)
        {
            HandleDwell(target, pointer);
        }
    }

    // =========================================
    // DRAW AND HIDE TRACKING RAY
    // =========================================

    private void DrawRay(Vector3 end, Color color)
    {
        if (trackingRay == null)
            return;

        trackingRay.enabled =
            showTrackingRay &&
            trackingRay.sharedMaterial != null;

        if (!trackingRay.enabled)
            return;

        trackingRay.startWidth = rayWidth;
        trackingRay.endWidth = rayWidth;

        trackingRay.SetPosition(
            0, smoothedOrigin);

        trackingRay.SetPosition(
            1, end);

        trackingRay.startColor = color;
        trackingRay.endColor = color;
    }

    private void HideRay()
    {
        if (trackingRay != null)
        {
            trackingRay.enabled = false;
        }
    }

    // =========================================
    // UPDATE UI CURSOR
    // =========================================

    private void UpdatePointer(
        Vector2 screenPosition)
    {
        if (cursorRect == null ||
            canvasRect == null)
            return;

        cursorRect.gameObject.SetActive(true);

        cursorRect.sizeDelta =
            new Vector2(pointerSize, pointerSize);

        if (RectTransformUtility
            .ScreenPointToLocalPointInRectangle(
                canvasRect,
                screenPosition,
                gameCamera,
                out Vector2 localPosition))
        {
            cursorRect.localPosition =
                new Vector3(
                    localPosition.x,
                    localPosition.y,
                    0f);
        }

        cursorRect.SetAsLastSibling();
    }

    // =========================================
    // BUTTON HOVER
    // =========================================

    private void UpdateHover(
        GameObject target,
        PointerEventData pointer)
    {
        if (hoveredObject == target)
            return;

        ClearHover();

        hoveredObject = target;

        if (hoveredObject != null)
        {
            ExecuteEvents.Execute(
                hoveredObject,
                pointer,
                ExecuteEvents.pointerEnterHandler);
        }
    }

    // =========================================
    // DWELL SELECTION
    // =========================================

    private void HandleDwell(
        GameObject target,
        PointerEventData pointer)
    {
        if (target == null || dwellConsumed)
            return;

        if (Time.unscaledTime - lastClickTime
            < clickCooldown)
            return;

        dwellTimer += Time.unscaledDeltaTime;

        float progress = Mathf.Clamp01(
            dwellTimer /
            Mathf.Max(dwellTime, 0.1f));

        if (progressImage != null)
        {
            progressImage.fillAmount = progress;
        }

        if (progress >= 1f)
        {
            dwellConsumed = true;

            TryClick(target, pointer);
        }
    }

    // =========================================
    // VALIDATE BUTTON
    // =========================================

    private bool IsValidButton(GameObject target)
    {
        if (target == null ||
            !target.activeInHierarchy)
            return false;

        Button button =
            target.GetComponent<Button>();

        return button != null &&
               button.isActiveAndEnabled &&
               button.IsInteractable();
    }

    // =========================================
    // CLICK BUTTON
    // =========================================

    private void TryClick(
        GameObject target,
        PointerEventData pointer)
    {
        if (!IsValidButton(target))
            return;

        if (Time.unscaledTime - lastClickTime
            < clickCooldown)
            return;

        lastClickTime = Time.unscaledTime;

        ExecuteEvents.Execute(
            target,
            pointer,
            ExecuteEvents.pointerClickHandler);
    }

    // =========================================
    // RESET HOVER
    // =========================================

    private void ClearHover()
    {
        if (hoveredObject != null &&
            EventSystem.current != null)
        {
            PointerEventData pointer =
                new PointerEventData(
                    EventSystem.current);

            pointer.pointerId =
                isLeft ? -10 : -11;

            ExecuteEvents.Execute(
                hoveredObject,
                pointer,
                ExecuteEvents.pointerExitHandler);
        }

        hoveredObject = null;

        dwellTimer = 0f;
        dwellConsumed = false;

        if (progressImage != null)
        {
            progressImage.fillAmount = 0f;
        }
    }

    // =========================================
    // RESET PINCH
    // =========================================

    private void ResetPinch()
    {
        pinchReady = false;
        pinchLocked = false;
        pinchConsumed = false;

        pinchTimer = 0f;

        lockedTarget = null;
    }

    // =========================================
    // CLEAR AIM
    // =========================================

    private void ClearAim()
    {
        ClearHover();

        pointerInitialized = false;

        // Preserve the recent target briefly
        // to tolerate finger movement while pinching.

        if (Time.unscaledTime - lastTargetTime
            > targetGraceTime)
        {
            lastValidTarget = null;
        }

        if (cursorRect != null)
        {
            cursorRect.gameObject.SetActive(false);
        }

        HideRay();
    }

    // =========================================
    // RESET TRACKING
    // =========================================

    private void ResetTracking(
        bool immediate = false)
    {
        ResetPinch();
        ClearHover();

        lastValidTarget = null;
        lastTargetTime = -100f;

        // Hide the ray immediately.
        // Never display a stale tracking ray.

        HideRay();

        if (cursorImage != null)
        {
            cursorImage.color = pointerColor;
        }

        // Retain cursor briefly during
        // temporary tracking interruptions.

        if (!immediate &&
            Time.unscaledTime - lastValidTrackingTime
            <= trackingGraceTime)
        {
            return;
        }

        pointerInitialized = false;
        poseInitialized = false;

        lastValidTrackingTime = -100f;

        if (cursorRect != null)
        {
            cursorRect.gameObject.SetActive(false);
        }
    }

    private void OnDisable()
    {
        ResetTracking(true);
    }

    private void OnDestroy()
    {
        if (trackingRay != null)
        {
            Destroy(trackingRay.gameObject);
        }

        if (runtimeRayMaterial != null)
        {
            Destroy(runtimeRayMaterial);
        }

        if (cursorRect != null)
        {
            Destroy(cursorRect.gameObject);
        }

        if (pointerSprite != null)
        {
            Destroy(pointerSprite);
        }

        if (pointerTexture != null)
        {
            Destroy(pointerTexture);
        }
    }
}
