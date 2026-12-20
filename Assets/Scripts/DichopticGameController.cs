
using UnityEngine;

public class DichopticGameController : MonoBehaviour
{
    public static DichopticGameController Instance
    {
        get;
        private set;
    }

    [Header("Material References")]

    public Material gameMaterial;
    public Material splitGameMaterial;

    [Header("Left Eye Settings")]

    [Range(0f, 1f)]
    public float leftContrast = 1f;

    [Range(0f, 1f)]
    public float leftBrightness = 1f;

    [Header("Right Eye Settings")]

    [Range(0f, 1f)]
    public float rightContrast = 1f;

    [Range(0f, 1f)]
    public float rightBrightness = 1f;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        DontDestroyOnLoad(gameObject);

        ApplySettings();
    }

    private void Update()
    {
        ApplySettings();
    }

    public void ApplySettings()
    {
        ApplyToMaterial(gameMaterial);
        ApplyToMaterial(splitGameMaterial);
    }

    private void ApplyToMaterial(Material material)
    {
        if (material == null)
            return;

        material.SetFloat(
            "_LeftContrast", leftContrast);

        material.SetFloat(
            "_LeftBrightness", leftBrightness);

        material.SetFloat(
            "_RightContrast", rightContrast);

        material.SetFloat(
            "_RightBrightness", rightBrightness);
    }

    public void ResetSettings()
    {
        leftContrast = 1f;
        leftBrightness = 1f;

        rightContrast = 1f;
        rightBrightness = 1f;

        ApplySettings();
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }
}
