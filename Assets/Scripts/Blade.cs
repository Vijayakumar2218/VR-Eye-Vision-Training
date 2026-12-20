
using UnityEngine;

public class Blade : MonoBehaviour
{
    public HandSlicer trackedHand;
    public Camera gameCamera;
    public Camera vrCamera;
    public Transform gameScreen;

    [Header("VR Display")]
    public bool fullscreenVR = false;

    public float sliceForce = 5f;
    public float minVelocity = 0.15f;

    [Header("Tracking Stability")]
    [Min(0f)] public float movementDeadzone = 0.025f;
    [Min(0f)] public float movementHoldTime = 0.12f;
    [Min(0f)] public float trackingGraceTime = 0.15f;
    [Min(0.01f)] public float maxViewportJump = 0.18f;

    public Vector3 direction { get; private set; }

    private Collider bladeColider;
    private TrailRenderer SliceTrail;
    private Rigidbody rb;

    private Vector3 previousPosition;
    private Vector3 targetPosition;
    private Vector2 previousUV;

    private bool wasTracked;
    private bool pendingMove;

    private int trackingVersion;

    private float lastMotion = float.NegativeInfinity;
    private float lastTracked = float.NegativeInfinity;

    private void Awake()
    {
        bladeColider = GetComponent<Collider>();
        SliceTrail = GetComponentInChildren<TrailRenderer>();

        rb = GetComponent<Rigidbody>();

        if (rb == null)
            rb = gameObject.AddComponent<Rigidbody>();

        rb.isKinematic = true;
        rb.useGravity = false;

        rb.collisionDetectionMode =
            CollisionDetectionMode.ContinuousSpeculative;

        rb.interpolation = RigidbodyInterpolation.None;

        ApplyBladeStyle();
        StopSlicing();
    }

    private void ApplyBladeStyle()
    {
        if (SliceTrail == null)
            return;

        BladeStyle style = BladeStyleData.GetSavedStyle();

        SliceTrail.colorGradient =
            BladeStyleData.GetGradient(style);

        SliceTrail.widthMultiplier =
            BladeStyleData.GetWidthMultiplier(style);

        SliceTrail.time =
            BladeStyleData.GetTrailTime(style);
    }

    private void Update()
    {
        if (trackedHand == null ||
            !trackedHand.isActiveAndEnabled ||
            gameCamera == null ||
            vrCamera == null)
        {
            StopSlicing();
            return;
        }

        if (!trackedHand.IsTracked)
        {
            SetSlicing(false);

            pendingMove = false;
            wasTracked = false;
            direction = Vector3.zero;

            if (Time.unscaledTime - lastTracked >
                trackingGraceTime)
            {
                StopSlicing();
            }

            return;
        }

        float x;
        float y;

        if (fullscreenVR)
        {
            Vector3 viewport =
                vrCamera.WorldToViewportPoint(
                    trackedHand.transform.position,
                    Camera.MonoOrStereoscopicEye.Mono);

            if (viewport.z <= 0f)
            {
                StopSlicing();
                return;
            }

            x = viewport.x;
            y = viewport.y;
        }
        else
        {
            if (gameScreen == null)
            {
                StopSlicing();
                return;
            }

            Vector3 rayDirection =
                trackedHand.transform.position -
                vrCamera.transform.position;

            if (rayDirection.sqrMagnitude < 0.000001f)
            {
                StopSlicing();
                return;
            }

            Ray ray = new Ray(
                vrCamera.transform.position,
                rayDirection.normalized);

            Plane screenPlane = new Plane(
                gameScreen.forward,
                gameScreen.position);

            if (!screenPlane.Raycast(
                ray, out float distance))
            {
                StopSlicing();
                return;
            }

            Vector3 localPoint =
                gameScreen.InverseTransformPoint(
                    ray.GetPoint(distance));

            x = localPoint.x + 0.5f;
            y = localPoint.y + 0.5f;
        }

        if (x < 0f || x > 1f ||
            y < 0f || y > 1f)
        {
            StopSlicing();
            return;
        }

        Vector2 uv = new Vector2(x, y);

        Vector3 newpos =
            gameCamera.ViewportToWorldPoint(
                new Vector3(x, y, 30f));

        newpos.z = 0f;

        lastTracked = Time.unscaledTime;

        if (!wasTracked ||
            trackingVersion != trackedHand.TrackingVersion ||
            Vector2.Distance(uv, previousUV) > maxViewportJump)
        {
            StopSlicing();

            rb.position = newpos;
            previousPosition = newpos;
            previousUV = uv;

            trackingVersion = trackedHand.TrackingVersion;
            wasTracked = true;

            return;
        }

        previousUV = uv;

        Vector3 movement =
            newpos - previousPosition;

        float speed = movement.magnitude /
            Mathf.Max(Time.unscaledDeltaTime, 0.0001f);

        if (movement.magnitude >= movementDeadzone &&
            speed > minVelocity)
        {
            direction = movement.normalized;
            lastMotion = Time.unscaledTime;
        }

        bool slicing =
            Time.unscaledTime - lastMotion <= movementHoldTime;

        SetSlicing(slicing);

        targetPosition = newpos;
        pendingMove = true;

        previousPosition = newpos;
    }

    private void FixedUpdate()
    {
        if (pendingMove && wasTracked)
        {
            rb.MovePosition(targetPosition);
            pendingMove = false;
        }
    }

    private void SetSlicing(bool slicing)
    {
        if (bladeColider != null)
            bladeColider.enabled = slicing;

        if (SliceTrail != null)
            SliceTrail.emitting = slicing;
    }

    private void StopSlicing()
    {
        wasTracked = false;
        pendingMove = false;
        direction = Vector3.zero;

        lastMotion = float.NegativeInfinity;

        SetSlicing(false);

        if (SliceTrail != null)
            SliceTrail.Clear();
    }

    private void OnEnable()
    {
        StopSlicing();
    }

    private void OnDisable()
    {
        StopSlicing();
    }
}
