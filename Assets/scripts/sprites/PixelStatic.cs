using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PixelStatic : MonoBehaviour
{
    public enum ArtType { Floor, Rock}

    [SerializeField] private ArtType artType;

    // Кэш: один спрайт на каждый тип, чтобы 100 тайлов пола не тратили лишнюю память
    private static readonly Dictionary<ArtType, Sprite> Cache = new();

    private void Awake()
    {
        if (!Cache.TryGetValue(artType, out Sprite sprite) || sprite == null)
        {
            sprite = CreateSprite(artType);
            Cache[artType] = sprite;
        }

        if (TryGetComponent(out SpriteRenderer sr)) sr.sprite = sprite;
        if (TryGetComponent(out Image img)) img.sprite = sprite;
    }

    private Sprite CreateSprite(ArtType type)
    {
        return type switch
        {
            ArtType.Floor => MakeFloor(),
            ArtType.Rock => FromMap(RockMap, RockPal),
            _ => null
        };
    }

    // Простой серый пол 16x16 с лёгкой рамкой плитки
    private Sprite MakeFloor()
    {
        var tex = new Texture2D(16, 16, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point };
        Color32 baseGray = new(135, 138, 145, 255);
        Color32 borderGray = new(115, 118, 125, 255);

        for (int y = 0; y < 16; y++)
            for (int x = 0; x < 16; x++)
                tex.SetPixel(x, y, (x == 15 || y == 0) ? borderGray : baseGray);

        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, 16, 16), new Vector2(0.5f, 0.5f), 16);
    }

    public Sprite FromMap(string[] map, Dictionary<char, Color32> pal)
    {
        return PixelArt.FromMap(map,pal);
    }

    private static readonly Dictionary<char, Color32> RockPal = new()
    {
        { 'o', new(150, 138, 120, 255) }, 
        { 'W', new(238, 232, 214, 255) }, 
        { 'S', new(196, 186, 164, 255) }
    };
    private static readonly string[] RockMap =
    {
        "................",
        "......oooo......",
        ".....oWWWWo.....",
        "...oWWWWWWWWo...",
        "..oWWWWWWSSWWo..",
        ".oWWWWWWWSWWWWo.",
        ".oWWWWWWWWWWWWo.",
        "..oSSWWWWWWSSo..",
        "...oSSSSSSSSo...",
        "....oooooooo....",
        "................"
    };

}
