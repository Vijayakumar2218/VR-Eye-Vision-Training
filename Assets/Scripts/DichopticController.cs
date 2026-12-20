
using UnityEngine;

public class DichopticController : MonoBehaviour
{
    [Header("Eye Materials")]
    public Material leftEyeMaterial;
    public Material rightEyeMaterial;

    [Header("Left Eye Settings")]
    [Range(0f, 1f)]
    public float leftContrast = 0.3f;

    [Range(0f, 1f)]
    public float leftBrightness = 1f;

    [Header("Right Eye Settings")]
    [Range(0f, 1f)]
    public float rightContrast = 1f;

    [Range(0f, 1f)]
    public float rightBrightness = 1f;

    [Header("Stimulus Settings")]
    [Range(2, 16)]
    public int checkerboardDensity = 8;

    void Update()
    {
        if (leftEyeMaterial != null)
        {
            leftEyeMaterial.SetFloat("_Contrast", leftContrast);
            leftEyeMaterial.SetFloat("_Brightness", leftBrightness);
            leftEyeMaterial.SetFloat("_CheckerSize", checkerboardDensity);
        }

        if (rightEyeMaterial != null)
        {
            rightEyeMaterial.SetFloat("_Contrast", rightContrast);
            rightEyeMaterial.SetFloat("_Brightness", rightBrightness);
            rightEyeMaterial.SetFloat("_CheckerSize", checkerboardDensity);
        }
    }
}
