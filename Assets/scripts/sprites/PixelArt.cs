using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PixelArt : MonoBehaviour
{

    public static Sprite FromMap(string[] map, Dictionary<char, Color32> pal)
    {
        int h = map.Length, w = map[0].Length;
        var tex = new Texture2D(w, h, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point };

        for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
                tex.SetPixel(x, h - 1 - y, pal.GetValueOrDefault(map[y][x], new Color32(0, 0, 0, 0)));

        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f), 16);
    }

}
