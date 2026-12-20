using UnityEngine;

public enum BladeStyle
{
    Fire = 0,
    Water = 1,
    Metal = 2
}

public static class BladeStyleData
{
    public const string PrefKey = "SelectedBladeStyle";

    public static BladeStyle GetSavedStyle()
    {
        return (BladeStyle)PlayerPrefs.GetInt(PrefKey, 0);
    }

    public static void SaveStyle(BladeStyle style)
    {
        PlayerPrefs.SetInt(PrefKey, (int)style);
        PlayerPrefs.Save();
    }

    public static Gradient GetGradient(BladeStyle style)
    {
        Gradient g = new Gradient();
        switch (style)
        {
            case BladeStyle.Fire:
                g.SetKeys(
                    new GradientColorKey[] {
                        new GradientColorKey(new Color(1f, 0.235f, 0f), 0f),
                        new GradientColorKey(new Color(1f, 1f, 0f), 1f)
                    },
                    new GradientAlphaKey[] {
                        new GradientAlphaKey(1f, 0f),
                        new GradientAlphaKey(1f, 1f)
                    });
                break;
            case BladeStyle.Water:
                g.SetKeys(
                    new GradientColorKey[] {
                        new GradientColorKey(new Color(0f, 0.5f, 1f), 0f),
                        new GradientColorKey(new Color(0.4f, 0.9f, 1f), 1f)
                    },
                    new GradientAlphaKey[] {
                        new GradientAlphaKey(1f, 0f),
                        new GradientAlphaKey(1f, 1f)
                    });
                break;
            case BladeStyle.Metal:
                g.SetKeys(
                    new GradientColorKey[] {
                        new GradientColorKey(new Color(0.85f, 0.85f, 0.9f), 0f),
                        new GradientColorKey(new Color(1f, 1f, 1f), 1f)
                    },
                    new GradientAlphaKey[] {
                        new GradientAlphaKey(1f, 0f),
                        new GradientAlphaKey(0.6f, 1f)
                    });
                break;
        }
        return g;
    }

    public static float GetWidthMultiplier(BladeStyle style)
    {
        switch (style)
        {
            case BladeStyle.Water: return 0.35f;
            case BladeStyle.Metal: return 0.3f;
            default: return 0.4f;
        }
    }

    public static float GetTrailTime(BladeStyle style)
    {
        switch (style)
        {
            case BladeStyle.Water: return 0.25f;
            case BladeStyle.Metal: return 0.15f;
            default: return 0.2f;
        }
    }

    public static string GetDisplayName(BladeStyle style)
    {
        switch (style)
        {
            case BladeStyle.Fire: return "FIRE";
            case BladeStyle.Water: return "WATER";
            case BladeStyle.Metal: return "METAL";
            default: return "FIRE";
        }
    }

    public static Color GetUIColor(BladeStyle style)
    {
        switch (style)
        {
            case BladeStyle.Fire: return new Color(1f, 0.4f, 0.1f);
            case BladeStyle.Water: return new Color(0.3f, 0.7f, 1f);
            case BladeStyle.Metal: return new Color(0.8f, 0.8f, 0.85f);
            default: return Color.white;
        }
    }
}
