using UnityEngine;

/// <summary>
/// Creates sprites at runtime. Attach to any object or call static methods.
/// Solves the issue of editor-generated sprites not persisting properly.
/// </summary>
public static class SpriteFactory
{
    public static Sprite CreateTriangle(Color color, bool pointUp, int size = 32)
    {
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Point;
        Color[] pixels = new Color[size * size];

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                int cy = pointUp ? y : (size - 1 - y);
                float halfWidth = (float)cy / size * (size / 2f);
                float center = size / 2f;

                if (x >= center - halfWidth && x <= center + halfWidth && cy > 2)
                    pixels[y * size + x] = color;
                else
                    pixels[y * size + x] = Color.clear;
            }
        }

        tex.SetPixels(pixels);
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 32f);
    }

    public static Sprite CreateDiamond(Color color, int size = 48)
    {
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Point;
        Color[] pixels = new Color[size * size];

        float center = size / 2f;
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float dx = Mathf.Abs(x - center);
                float dy = Mathf.Abs(y - center);
                if ((dx / (size / 2f) + dy / (size / 2f)) <= 1f)
                {
                    float dist = dx / (size / 2f) + dy / (size / 2f);
                    Color c = Color.Lerp(color, Color.white, dist > 0.7f ? (dist - 0.7f) * 2f : 0f);
                    pixels[y * size + x] = c;
                }
                else
                    pixels[y * size + x] = Color.clear;
            }
        }

        tex.SetPixels(pixels);
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 32f);
    }

    public static Sprite CreateRect(Color color, int w = 4, int h = 12)
    {
        Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Point;
        Color[] pixels = new Color[w * h];

        for (int i = 0; i < pixels.Length; i++)
            pixels[i] = color;

        tex.SetPixels(pixels);
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f), 16f);
    }
}
