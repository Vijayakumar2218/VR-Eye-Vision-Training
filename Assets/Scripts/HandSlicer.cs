
using System;
using UnityEngine;
using VIVE.OpenXR;
using VIVE.OpenXR.Hand;

[DefaultExecutionOrder(-100)]
public class HandSlicer : MonoBehaviour
{
    public bool isLeft = false;
    public float sliceForce = 5f;
    public float minVelocity = 0.12f;

    public bool IsTracked { get; private set; }
    public Vector3 direction { get; private set; }
    public int TrackingVersion { get; private set; }

    private Collider handCollider;
    private Vector3 previousPosition;
    private bool wasTracked;

    void Awake()
    {
        handCollider = GetComponent<Collider>();

        if (handCollider != null)
            handCollider.enabled = false;
    }

    void Update()
    {
        if (!XR_EXT_hand_tracking.Interop.GetJointLocations(
            isLeft, out XrHandJointLocationEXT[] joints)
            || joints == null || joints.Length == 0)
        {
            TrackingLost();
            return;
        }

        var palm = joints[0];

        bool positionTracked =
            ((UInt64)palm.locationFlags &
            (UInt64)XrSpaceLocationFlags
            .XR_SPACE_LOCATION_POSITION_TRACKED_BIT) != 0;

        if (!positionTracked)
        {
            TrackingLost();
            return;
        }

        transform.localPosition = new Vector3(
            palm.pose.position.x,
            palm.pose.position.y,
            -palm.pose.position.z
        );

        bool orientationTracked =
            ((UInt64)palm.locationFlags &
            (UInt64)XrSpaceLocationFlags
            .XR_SPACE_LOCATION_ORIENTATION_TRACKED_BIT) != 0;

        if (orientationTracked)
        {
            transform.localRotation = new Quaternion(
                palm.pose.orientation.x,
                palm.pose.orientation.y,
                -palm.pose.orientation.z,
                -palm.pose.orientation.w
            );
        }

        IsTracked = true;

        if (!wasTracked)
        {
            TrackingVersion++;
            previousPosition = transform.position;
            wasTracked = true;
            direction = Vector3.zero;

            if (handCollider != null)
                handCollider.enabled = false;

            return;
        }

        Vector3 movement =
            transform.position - previousPosition;

        float velocity = movement.magnitude /
            Mathf.Max(Time.unscaledDeltaTime, 0.0001f);

        direction = movement.normalized;

        if (handCollider != null)
            handCollider.enabled = velocity > minVelocity;

        previousPosition = transform.position;
    }

    void TrackingLost()
    {
        IsTracked = false;
        wasTracked = false;
        direction = Vector3.zero;

        if (handCollider != null)
            handCollider.enabled = false;
    }

    void OnDisable()
    {
        TrackingLost();
    }
}
