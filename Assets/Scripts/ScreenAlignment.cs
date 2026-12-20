
using UnityEngine;
using System.Collections;

public class ScreenAlignment : MonoBehaviour
{
    public Transform vrCamera;
    public float distance = 2f;
    public float alignmentDelay = 3f;

    private IEnumerator Start()
    {
        yield return new WaitForSecondsRealtime(
            alignmentDelay);

        CenterScreen();
    }

    public void CenterScreen()
    {
        if (vrCamera == null)
            return;

        Vector3 forward = vrCamera.forward;

        // Remove vertical tilt.
        forward.y = 0f;

        if (forward.sqrMagnitude < 0.0001f)
            return;

        forward.Normalize();

        // Position directly in front of the user.
        transform.position =
            vrCamera.position + forward * distance;

        // Keep the screen upright.
        transform.rotation =
            Quaternion.LookRotation(
                forward, Vector3.up);
    }
}
