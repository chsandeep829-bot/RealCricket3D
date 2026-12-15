#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEngine;

public static class CricketGameBranding
{
    private const string Folder = "Assets/Branding";
    private const string IconPath = Folder + "/SandeepCricketIcon.png";

    public static void ApplyAndroidBranding()
    {
        if (!AssetDatabase.IsValidFolder(Folder))
            AssetDatabase.CreateFolder("Assets", "Branding");

        const int size = 512;
        Texture2D texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
        Color[] pixels = new Color[size * size];
        for (int y = 0; y < size; y++)
        {
            float t = y / (float)(size - 1);
            Color row = Color.Lerp(new Color(0.008f, 0.025f, 0.075f), new Color(0.02f, 0.22f, 0.38f), t);
            for (int x = 0; x < size; x++)
            {
                float glow = Mathf.Clamp01(1f - Vector2.Distance(new Vector2(x, y), new Vector2(255, 285)) / 390f) * 0.10f;
                pixels[y * size + x] = row + new Color(glow * 0.3f, glow * 0.55f, glow, 0f);
            }
        }
        texture.SetPixels(pixels);
        DrawCircle(texture, 256, 256, 226, new Color(1f, 0.66f, 0.08f));
        DrawCircle(texture, 256, 256, 210, new Color(0.012f, 0.045f, 0.11f));
        DrawLine(texture, 130, 116, 320, 390, 23, new Color(0.88f, 0.72f, 0.43f));
        DrawLine(texture, 122, 103, 315, 377, 9, new Color(1f, 0.88f, 0.62f));
        DrawCircle(texture, 346, 151, 67, new Color(0.76f, 0.035f, 0.055f));
        DrawCircle(texture, 346, 151, 58, new Color(0.86f, 0.045f, 0.065f));
        DrawLine(texture, 298, 108, 385, 190, 5, Color.white);
        DrawLine(texture, 302, 190, 388, 108, 5, Color.white);
        DrawLine(texture, 186, 118, 186, 365, 12, new Color(1f, 0.73f, 0.17f));
        DrawLine(texture, 220, 112, 220, 365, 12, new Color(1f, 0.73f, 0.17f));
        DrawLine(texture, 254, 108, 254, 365, 12, new Color(1f, 0.73f, 0.17f));
        DrawLine(texture, 170, 365, 270, 365, 13, new Color(1f, 0.73f, 0.17f));
        texture.Apply(false, false);
        File.WriteAllBytes(IconPath, texture.EncodeToPNG());
        Object.DestroyImmediate(texture);

        AssetDatabase.ImportAsset(IconPath, ImportAssetOptions.ForceUpdate);
        TextureImporter importer = AssetImporter.GetAtPath(IconPath) as TextureImporter;
        if (importer != null)
        {
            importer.textureType = TextureImporterType.Default;
            importer.alphaIsTransparency = false;
            importer.mipmapEnabled = false;
            importer.maxTextureSize = 512;
            importer.SaveAndReimport();
        }

        Texture2D icon = AssetDatabase.LoadAssetAtPath<Texture2D>(IconPath);
        if (icon != null)
        {
            int[] iconSizes = PlayerSettings.GetIconSizes(NamedBuildTarget.Android, IconKind.Application);
            Texture2D[] iconSet = new Texture2D[iconSizes.Length];
            for (int i = 0; i < iconSet.Length; i++) iconSet[i] = icon;
            PlayerSettings.SetIcons(NamedBuildTarget.Android, iconSet, IconKind.Application);

            PlatformIconKind[] iconKinds = PlayerSettings.GetSupportedIconKinds(NamedBuildTarget.Android);
            foreach (PlatformIconKind iconKind in iconKinds)
            {
                PlatformIcon[] platformIcons = PlayerSettings.GetPlatformIcons(NamedBuildTarget.Android, iconKind);
                foreach (PlatformIcon platformIcon in platformIcons)
                {
                    for (int layer = 0; layer < platformIcon.maxLayerCount; layer++)
                        platformIcon.SetTexture(icon, layer);
                }
                PlayerSettings.SetPlatformIcons(NamedBuildTarget.Android, iconKind, platformIcons);
            }
        }

        PlayerSettings.productName = "Sandeep Cricket 3D";
        PlayerSettings.companyName = "Sandeep Studio";
        PlayerSettings.bundleVersion = "1.0.0";
        PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, "com.sandeep.realcricket3d");
        AssetDatabase.SaveAssets();
        Debug.Log("Sandeep Cricket 3D branding and Android launcher icon applied.");
    }

    private static void DrawCircle(Texture2D texture, int cx, int cy, int radius, Color color)
    {
        int r2 = radius * radius;
        for (int y = -radius; y <= radius; y++)
        for (int x = -radius; x <= radius; x++)
            if (x * x + y * y <= r2) texture.SetPixel(cx + x, cy + y, color);
    }

    private static void DrawLine(Texture2D texture, int x0, int y0, int x1, int y1, int width, Color color)
    {
        int steps = Mathf.Max(Mathf.Abs(x1 - x0), Mathf.Abs(y1 - y0));
        for (int i = 0; i <= steps; i++)
        {
            float t = steps == 0 ? 0f : i / (float)steps;
            int x = Mathf.RoundToInt(Mathf.Lerp(x0, x1, t));
            int y = Mathf.RoundToInt(Mathf.Lerp(y0, y1, t));
            int radius = width / 2;
            for (int oy = -radius; oy <= radius; oy++)
            for (int ox = -radius; ox <= radius; ox++)
                if (ox * ox + oy * oy <= radius * radius)
                {
                    int px = x + ox, py = y + oy;
                    if (px >= 0 && py >= 0 && px < texture.width && py < texture.height)
                        texture.SetPixel(px, py, color);
                }
        }
    }
}
#endif
